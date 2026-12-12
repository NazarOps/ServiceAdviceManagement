using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using ServiceAdviceManagement.Domain.Entities;
using ServiceAdviceManagement.Infrastructure.Database;
using Xunit;

namespace ServiceAdviceManagement.IntegrationTests;

public sealed class MetricsTests
{
    [Fact, Trait("Krav", "AK-3.3.1"), Trait("Krav", "AK-3.3.4")]
    public async Task Metrics_include_all_analysts_closed_reports_and_all_inspection_outcomes()
    {
        using var factory = new ApiFactory(); await factory.InitializeAsync();
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var author = db.Users.Single(x => x.UserName == "analyst.demo");
            var technician = db.Users.Single(x => x.UserName == "tech.north");
            var engine = db.Engines.First(x => x.DealershipId == DemoData.NorthId);
            var outcomes = new[] { "Confirmed", "Confirmed", "NotConfirmed", "Inconclusive", "UnableToPerform" };
            for (var index = 0; index < 7; index++)
            {
                var advice = new ServiceAdvice
                {
                    Id = Guid.NewGuid(),
                    EngineId = engine.Id,
                    DealershipId = engine.DealershipId,
                    AnalystId = author.Id,
                    Title = "Syntetiskt mättest",
                    Instruction = "Enbart testunderlag",
                    Type = "Inspection",
                    Priority = "Low",
                    DueDate = DateTime.UtcNow.Date.AddDays(1),
                    Status = index < 2 ? "Closed" : index < 5 ? "Reported" : index == 5 ? "Sent" : "Cancelled",
                    CreatedAtUtc = DateTime.UtcNow,
                    Version = Guid.NewGuid()
                };
                db.ServiceAdvices.Add(advice);
                if (index < 5) db.ServiceReports.Add(new ServiceReport
                {
                    Id = Guid.NewGuid(),
                    ServiceAdviceId = advice.Id,
                    ReportedById = technician.Id,
                    InspectionOutcome = outcomes[index],
                    ResolutionOutcome = "NotPerformed",
                    Findings = "Syntetiska fynd",
                    ActionsTaken = "Ingen åtgärd",
                    Explanation = "Testunderlag",
                    ReportedAtUtc = DateTime.UtcNow
                });
            }
            await db.SaveChangesAsync();
        }
        using var reader = await ApiSession.Login(factory, "analyst2.demo");
        var metrics = await reader.GetFromJsonAsync<JsonElement>("/api/metrics");
        Assert.Equal(5, metrics.GetProperty("responseRate").GetProperty("numerator").GetInt32());
        Assert.Equal(6, metrics.GetProperty("responseRate").GetProperty("denominator").GetInt32());
        Assert.Equal(83.3m, metrics.GetProperty("responseRate").GetProperty("percentage").GetDecimal());
        Assert.Equal(40m, metrics.GetProperty("accuracy").GetProperty("percentage").GetDecimal());
        Assert.Equal(95, metrics.GetProperty("responseTarget").GetInt32());
    }

    [Fact, Trait("Krav", "AK-3.3.2")]
    public async Task Empty_dataset_has_null_percentages()
    {
        using var factory = new ApiFactory(); await factory.InitializeAsync();
        using var reader = await ApiSession.Login(factory, "analyst.demo");
        var metrics = await reader.GetFromJsonAsync<JsonElement>("/api/metrics");
        Assert.Equal(JsonValueKind.Null, metrics.GetProperty("responseRate").GetProperty("percentage").ValueKind);
        Assert.Equal(JsonValueKind.Null, metrics.GetProperty("accuracy").GetProperty("percentage").ValueKind);
    }
}
