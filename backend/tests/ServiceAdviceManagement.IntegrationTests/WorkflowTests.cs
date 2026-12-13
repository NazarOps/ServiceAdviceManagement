using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using ServiceAdviceManagement.Application;
using ServiceAdviceManagement.Application.Abstractions;
using ServiceAdviceManagement.Application.Commands;
using ServiceAdviceManagement.Infrastructure.Database;
using Xunit;

namespace ServiceAdviceManagement.IntegrationTests;

public sealed class WorkflowTests
{
    private sealed class Scenario : IDisposable
    {
        public ApiFactory Factory { get; } = new();
        public HttpClient Analyst { get; private set; } = null!;
        public HttpClient Manager { get; private set; } = null!;
        public HttpClient Technician { get; private set; } = null!;
        public Guid Id { get; private set; }
        public Guid Version { get; private set; }
        public static async Task<Scenario> Create()
        {
            var scenario = new Scenario(); await scenario.Factory.InitializeAsync();
            scenario.Analyst = await ApiSession.Login(scenario.Factory, "analyst.demo");
            scenario.Manager = await ApiSession.Login(scenario.Factory, "manager.north");
            scenario.Technician = await ApiSession.Login(scenario.Factory, "tech.north");
            var result = await ApiSession.CreateAdvice(scenario.Analyst);
            scenario.Id = result.GetProperty("id").GetGuid(); scenario.Version = result.GetProperty("version").GetGuid();
            return scenario;
        }
        public async Task Assign(string name = "tech.north")
        {
            var list = await Manager.GetFromJsonAsync<JsonElement>("/api/technicians");
            var id = list.EnumerateArray().Single(x => x.GetProperty("userName").GetString() == name).GetProperty("id").GetGuid();
            await Command(Manager, "assignment", new { technicianId = id, version = Version });
        }
        public Task Start() => Command(Technician, "start", new { version = Version });
        public object ReportBody() => new
        {
            version = Version,
            inspectionOutcome = "Confirmed",
            resolutionOutcome = "UnableToResolve",
            findings = "Syntetisk avvikelse",
            actionsTaken = "Påhittad felsökning",
            workDurationMinutes = 37,
            explanation = "Demodel saknas"
        };
        public async Task Command(HttpClient client, string operation, object body, HttpStatusCode expected = HttpStatusCode.OK)
        {
            var response = await client.PostAsJsonAsync($"/api/advice/{Id}/{operation}", body);
            Assert.Equal(expected, response.StatusCode);
            if (response.IsSuccessStatusCode) Version = (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("version").GetGuid();
        }
        public Task<JsonElement> Detail() => Analyst.GetFromJsonAsync<JsonElement>($"/api/advice/{Id}");
        public void Dispose() { Analyst.Dispose(); Manager.Dispose(); Technician.Dispose(); Factory.Dispose(); }
    }

    [Fact, Trait("Krav", "AK-3.5.2"), Trait("Krav", "AK-3.1.8")]
    public async Task Full_workflow_preserves_deadline_duration_report_and_history_even_when_unresolved()
    {
        using var s = await Scenario.Create();
        var due = (await s.Detail()).GetProperty("dueDate").GetString();
        await s.Assign(); await s.Start();
        await s.Command(s.Technician, "report", s.ReportBody(), HttpStatusCode.Created);
        using var otherAnalyst = await ApiSession.Login(s.Factory, "analyst2.demo");
        var report = await otherAnalyst.GetFromJsonAsync<JsonElement>($"/api/advice/{s.Id}/report");
        Assert.Equal(37, report.GetProperty("workDurationMinutes").GetInt32());
        Assert.Equal("tech.north", report.GetProperty("reportedByName").GetString());
        Assert.Equal("UnableToResolve", report.GetProperty("resolutionOutcome").GetString());
        await s.Command(otherAnalyst, "close", new { version = s.Version, reportRead = false }, HttpStatusCode.BadRequest);
        await s.Command(otherAnalyst, "close", new { version = s.Version, reportRead = true });
        var detail = await s.Detail();
        Assert.Equal("Closed", detail.GetProperty("status").GetString());
        Assert.Equal("analyst2.demo", detail.GetProperty("closedByName").GetString());
        Assert.Equal(due, detail.GetProperty("dueDate").GetString());
        var events = await s.Analyst.GetFromJsonAsync<JsonElement>($"/api/advice/{s.Id}/events");
        Assert.Equal(new[] { "Created", "Assigned", "Started", "Reported", "Closed" }, events.EnumerateArray().Select(x => x.GetProperty("eventType").GetString()));
        await s.Command(otherAnalyst, "close", new { version = s.Version, reportRead = true }, HttpStatusCode.Conflict);
        Assert.Equal(HttpStatusCode.MethodNotAllowed, (await s.Technician.PutAsJsonAsync($"/api/advice/{s.Id}/report", s.ReportBody())).StatusCode);
        using var scope = s.Factory.Services.CreateScope();
        Assert.Single(scope.ServiceProvider.GetRequiredService<AppDbContext>().ServiceReports);
    }

    [Theory, Trait("Abuse", "MB-3")]
    [InlineData("analyst.demo", "assignment")]
    [InlineData("manager.north", "close")]
    [InlineData("tech.north", "cancel")]
    public async Task Every_role_has_a_forbidden_operation_that_leaves_data_unchanged(string user, string operation)
    {
        using var s = await Scenario.Create(); using var client = await ApiSession.Login(s.Factory, user);
        var version = s.Version;
        await s.Command(client, operation, new { version }, HttpStatusCode.Forbidden);
        var detail = await s.Detail();
        Assert.Equal("Sent", detail.GetProperty("status").GetString());
        Assert.Equal(version, detail.GetProperty("version").GetGuid());
    }

    [Theory, Trait("Abuse", "MB-1"), Trait("Abuse", "MB-2.3")]
    [InlineData("manager.south")]
    [InlineData("tech.south")]
    public async Task Foreign_dealer_cannot_read_lists_details_reports_or_events(string name)
    {
        using var s = await Scenario.Create(); using var foreign = await ApiSession.Login(s.Factory, name);
        foreach (var suffix in new[] { "", "/report", "/events" })
            Assert.Equal(HttpStatusCode.NotFound, (await foreign.GetAsync($"/api/advice/{s.Id}{suffix}")).StatusCode);
        var page = await foreign.GetFromJsonAsync<JsonElement>("/api/advice");
        Assert.Equal(0, page.GetProperty("total").GetInt32());
        Assert.Equal(HttpStatusCode.Forbidden, (await foreign.GetAsync("/api/metrics")).StatusCode);
    }

    [Fact, Trait("Abuse", "MB-2.3")]
    public async Task Foreign_dealer_cannot_start_or_report_advice()
    {
        using var s = await Scenario.Create();
        await s.Assign();

        using var foreignTechnician = await ApiSession.Login(
            s.Factory, "tech.south");

        var assignedVersion = s.Version;

        // Foreign technician cannot start the advice.
        await s.Command(foreignTechnician, "start", new
        {
            version = assignedVersion
        }, HttpStatusCode.NotFound);

        var afterRejectedStart = await s.Detail();

        Assert.Equal("Assigned",
            afterRejectedStart.GetProperty("status").GetString());

        Assert.Equal(assignedVersion,
            afterRejectedStart.GetProperty("version").GetGuid());

        Assert.Equal(JsonValueKind.Null,
            afterRejectedStart.GetProperty("startedAtUtc").ValueKind);

        // The assigned technician starts the advice.
        await s.Start();

        var startedVersion = s.Version;

        // Foreign technician cannot report the advice.
        await s.Command(
            foreignTechnician,
            "report",
            s.ReportBody(),
            HttpStatusCode.NotFound);

        var afterRejectedReport = await s.Detail();

        Assert.Equal("InProgress",
            afterRejectedReport.GetProperty("status").GetString());

        Assert.Equal(startedVersion,
            afterRejectedReport.GetProperty("version").GetGuid());

        Assert.Equal(JsonValueKind.Null,
            afterRejectedReport.GetProperty("reportedAtUtc").ValueKind);

        // Verify persisted data.
        using var scope = s.Factory.Services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        Assert.Empty(db.ServiceReports);
        Assert.Equal(3, db.AdviceEvents.Count());

        Assert.Equal("InProgress", db.ServiceAdvices.Single().Status);
        Assert.Equal(startedVersion, db.ServiceAdvices.Single().Version);
    }

    [Theory, Trait("Abuse", "MB-4")]
    [InlineData("inactive.north")]
    [InlineData("tech.south")]
    public async Task Inactive_and_foreign_technicians_cannot_be_assigned(string name)
    {
        using var s = await Scenario.Create();
        using var scope = s.Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var id = db.Users.Single(x => x.UserName == name).Id;
        await s.Command(s.Manager, "assignment", new { technicianId = id, version = s.Version }, HttpStatusCode.BadRequest);
        Assert.Single(db.AdviceEvents);
        Assert.Equal("Sent", (await s.Detail()).GetProperty("status").GetString());
    }

    [Fact, Trait("Krav", "AK-2.3.1"), Trait("Abuse", "MB-2.1")]
    public async Task Reassignment_moves_start_rights_and_does_not_reset_deadline()
    {
        using var s = await Scenario.Create(); await s.Assign();
        var initial = await s.Detail();
        var technicians = await s.Manager.GetFromJsonAsync<JsonElement>("/api/technicians");
        var replacement = technicians.EnumerateArray().Single(x => x.GetProperty("userName").GetString() == "tech2.north").GetProperty("id").GetGuid();
        await s.Command(s.Manager, "reassignment", new { technicianId = replacement, version = s.Version });
        Assert.Equal(HttpStatusCode.OK, (await s.Technician.GetAsync($"/api/advice/{s.Id}")).StatusCode);
        await s.Command(s.Technician, "start", new { version = s.Version }, HttpStatusCode.Forbidden);
        using var newTechnician = await ApiSession.Login(s.Factory, "tech2.north");
        await s.Command(newTechnician, "start", new { version = s.Version });
        await s.Command(s.Technician, "report", s.ReportBody(), HttpStatusCode.Forbidden);
        await s.Command(s.Manager, "reassignment", new { technicianId = replacement, version = s.Version }, HttpStatusCode.Conflict);
        Assert.Equal(initial.GetProperty("dueDate").GetString(), (await s.Detail()).GetProperty("dueDate").GetString());
    }

    [Fact, Trait("Abuse", "MB-2.2")]
    public async Task Previous_technician_cannot_write_with_stale_version_after_reassignment()
    {
        using var s = await Scenario.Create();
        await s.Assign();

        var staleVersion = s.Version;

        var technicians = await s.Manager
            .GetFromJsonAsync<JsonElement>("/api/technicians");

        var replacement = technicians.EnumerateArray()
            .Single(x => x.GetProperty("userName").GetString() == "tech2.north")
            .GetProperty("id").GetGuid();

        await s.Command(s.Manager, "reassignment", new
        {
            technicianId = replacement,
            version = s.Version
        });

        var reassignedVersion = s.Version;

        // Previous technician can still read the open advice.
        Assert.Equal(HttpStatusCode.OK,
            (await s.Technician.GetAsync($"/api/advice/{s.Id}")).StatusCode);

        // Previous technician cannot start using the stale version.
        await s.Command(s.Technician, "start", new
        {
            version = staleVersion
        }, HttpStatusCode.Conflict);

        var afterRejectedStart = await s.Detail();

        Assert.Equal("Assigned",
            afterRejectedStart.GetProperty("status").GetString());

        Assert.Equal(reassignedVersion,
            afterRejectedStart.GetProperty("version").GetGuid());

        Assert.Equal(replacement,
            afterRejectedStart.GetProperty("assignedTechnicianId").GetGuid());

        Assert.Equal(JsonValueKind.Null,
            afterRejectedStart.GetProperty("startedAtUtc").ValueKind);

        // The newly assigned technician starts the advice.
        using var newTechnician = await ApiSession.Login(
            s.Factory, "tech2.north");

        await s.Command(newTechnician, "start", new
        {
            version = s.Version
        });

        var startedVersion = s.Version;

        // Previous technician cannot report using the stale version.
        await s.Command(s.Technician, "report", new
        {
            version = staleVersion,
            inspectionOutcome = "Confirmed",
            resolutionOutcome = "Resolved",
            findings = "Syntetisk avvikelse",
            actionsTaken = "Påhittad åtgärd",
            workDurationMinutes = 15,
            explanation = (string?)null
        }, HttpStatusCode.Conflict);

        var afterRejectedReport = await s.Detail();

        Assert.Equal("InProgress",
            afterRejectedReport.GetProperty("status").GetString());

        Assert.Equal(startedVersion,
            afterRejectedReport.GetProperty("version").GetGuid());

        Assert.Equal(replacement,
            afterRejectedReport.GetProperty("assignedTechnicianId").GetGuid());

        Assert.Equal(JsonValueKind.Null,
            afterRejectedReport.GetProperty("reportedAtUtc").ValueKind);

        // Verify persisted data.
        using var scope = s.Factory.Services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        Assert.Empty(db.ServiceReports);
        Assert.Equal(4, db.AdviceEvents.Count());

        Assert.Equal("InProgress", db.ServiceAdvices.Single().Status);
        Assert.Equal(startedVersion, db.ServiceAdvices.Single().Version);
    }

    [Fact, Trait("Krav", "AK-3.1.6"), Trait("Abuse", "MB-5")]
    public async Task Reports_require_start_valid_fields_and_cannot_be_overwritten()
    {
        using var s = await Scenario.Create(); await s.Assign();
        await s.Command(s.Technician, "report", s.ReportBody(), HttpStatusCode.Conflict);
        await s.Start();
        await s.Command(s.Technician, "report", new { version = s.Version, inspectionOutcome = "UnableToPerform", resolutionOutcome = "NotPerformed", findings = "Hinder", actionsTaken = "Ingen åtgärd", workDurationMinutes = 0 }, HttpStatusCode.BadRequest);
        using (var scope = s.Factory.Services.CreateScope()) Assert.Empty(scope.ServiceProvider.GetRequiredService<AppDbContext>().ServiceReports);
        await s.Command(s.Technician, "report", s.ReportBody(), HttpStatusCode.Created);
        await s.Command(s.Technician, "report", s.ReportBody(), HttpStatusCode.Conflict);
        using var finalScope = s.Factory.Services.CreateScope();
        var db = finalScope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.Single(db.ServiceReports); Assert.Single(db.AdviceEvents.Where(x => x.EventType == "Reported"));
    }

    [Fact, Trait("Krav", "AK-1.5.1")]
    public async Task Cancel_preserves_advice_and_terminal_state()
    {
        using var s = await Scenario.Create(); await s.Command(s.Analyst, "cancel", new { version = s.Version });
        Assert.Equal("Cancelled", (await s.Detail()).GetProperty("status").GetString());
        await s.Command(s.Analyst, "cancel", new { version = s.Version }, HttpStatusCode.Conflict);
        Assert.Equal(HttpStatusCode.MethodNotAllowed, (await s.Analyst.DeleteAsync($"/api/advice/{s.Id}")).StatusCode);
    }

    [Fact, Trait("Abuse", "MB-5.1")]
    public async Task Persistence_failure_rolls_back_report_status_and_event()
    {
        using var s = await Scenario.Create(); await s.Assign(); await s.Start();
        var before = s.Version; s.Factory.FailNextAdviceUpdate = true;
        await s.Command(s.Technician, "report", s.ReportBody(), HttpStatusCode.InternalServerError);
        using var scope = s.Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.Empty(db.ServiceReports); Assert.Empty(db.AdviceEvents.Where(x => x.EventType == "Reported"));
        Assert.Equal("InProgress", db.ServiceAdvices.Single().Status); Assert.Equal(before, db.ServiceAdvices.Single().Version);
    }

    [Fact, Trait("Krav", "AK-2.2.3")]
    public async Task Database_version_check_rejects_a_second_writer_with_a_cached_snapshot()
    {
        using var s = await Scenario.Create();
        using var first = s.Factory.Services.CreateScope(); using var second = s.Factory.Services.CreateScope();
        var db1 = first.ServiceProvider.GetRequiredService<AppDbContext>();
        var db2 = second.ServiceProvider.GetRequiredService<AppDbContext>();
        var advice1 = db1.ServiceAdvices.Single(); var advice2 = db2.ServiceAdvices.Single();
        var account = db1.Users.Single(x => x.UserName == "analyst.demo");
        var user = new CurrentUser(account.Id, account.UserName, account.Role, account.DealershipId);
        var command = new CancelAdviceCommand(s.Id, advice2.Version, user);
        await first.ServiceProvider.GetRequiredService<ICommandHandler<CancelAdviceCommand, AdviceResult>>().Handle(command, default);
        var error = await Assert.ThrowsAsync<RequestException>(() => second.ServiceProvider.GetRequiredService<ICommandHandler<CancelAdviceCommand, AdviceResult>>().Handle(command, default));
        Assert.Equal(409, error.StatusCode);
        using var check = s.Factory.Services.CreateScope();
        Assert.Equal(2, check.ServiceProvider.GetRequiredService<AppDbContext>().AdviceEvents.Count());
    }
}
