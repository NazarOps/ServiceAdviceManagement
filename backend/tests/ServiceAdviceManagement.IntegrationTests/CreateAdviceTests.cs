using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using ServiceAdviceManagement.Infrastructure.Database;
using Xunit;

namespace ServiceAdviceManagement.IntegrationTests;

public sealed class CreateAdviceTests
{
    [Fact, Trait("Krav", "AK-1.2.1")]
    public async Task Server_assigns_recipient_actor_timestamp_and_created_event_atomically()
    {
        using var factory = new ApiFactory(); await factory.InitializeAsync();
        using var analyst = await ApiSession.Login(factory, "analyst.demo");
        var result = await ApiSession.CreateAdvice(analyst);
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var advice = db.ServiceAdvices.Single(x => x.Id == result.GetProperty("id").GetGuid());
        Assert.Equal(DemoData.NorthId, advice.DealershipId);
        Assert.Equal("Sent", advice.Status);
        Assert.Equal(db.Users.Single(x => x.UserName == "analyst.demo").Id, advice.AnalystId);
        Assert.NotEqual(default, advice.CreatedAtUtc);
        Assert.Equal(advice.AnalystId, db.AdviceEvents.Single().ActorId);
        Assert.Equal("Created", db.AdviceEvents.Single().EventType);
    }

    [Fact, Trait("Abuse", "MB-3")]
    public async Task Forged_actor_and_status_are_rejected_without_writing()
    {
        using var factory = new ApiFactory(); await factory.InitializeAsync();
        using var analyst = await ApiSession.Login(factory, "analyst.demo");
        var response = await analyst.PostAsJsonAsync("/api/advice", new { analystId = Guid.NewGuid(), status = "Closed" });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var scope = factory.Services.CreateScope();
        Assert.Empty(scope.ServiceProvider.GetRequiredService<AppDbContext>().ServiceAdvices);
    }
}
