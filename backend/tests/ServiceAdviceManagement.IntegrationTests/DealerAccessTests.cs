using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace ServiceAdviceManagement.IntegrationTests;

public sealed class DealerAccessTests
{
    [Fact, Trait("Krav", "AK-2.1.1"), Trait("Abuse", "MB-1")]
    public async Task Manager_only_sees_own_engines_list_and_detail()
    {
        using var factory = new ApiFactory(); await factory.InitializeAsync();
        using var analyst = await ApiSession.Login(factory, "analyst.demo");
        var north = await ApiSession.CreateAdvice(analyst);
        var south = await ApiSession.CreateAdvice(analyst, "DEMO-ENGINE-003");
        using var manager = await ApiSession.Login(factory, "manager.north");
        var page = await manager.GetFromJsonAsync<JsonElement>("/api/advice");
        Assert.Equal(1, page.GetProperty("total").GetInt32());
        Assert.Equal(north.GetProperty("id").GetGuid(), page.GetProperty("items")[0].GetProperty("id").GetGuid());
        Assert.Equal(HttpStatusCode.NotFound, (await manager.GetAsync($"/api/advice/{south.GetProperty("id").GetGuid()}")).StatusCode);
        var engines = await manager.GetFromJsonAsync<JsonElement>("/api/engines");
        Assert.Equal(2, engines.GetArrayLength());
        Assert.All(engines.EnumerateArray(), engine => Assert.Equal("Demo Marin Norr", engine.GetProperty("dealershipName").GetString()));
    }
}
