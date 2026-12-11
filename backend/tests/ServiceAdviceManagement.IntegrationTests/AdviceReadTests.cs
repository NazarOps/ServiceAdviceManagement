using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace ServiceAdviceManagement.IntegrationTests;

public sealed class AdviceReadTests
{
    [Fact, Trait("Krav", "AK-1.3.1")]
    public async Task Analyst_can_read_another_analysts_advice_and_page_results()
    {
        using var factory = new ApiFactory(); await factory.InitializeAsync();
        using var author = await ApiSession.Login(factory, "analyst.demo");
        var first = await ApiSession.CreateAdvice(author);
        await ApiSession.CreateAdvice(author);
        using var reader = await ApiSession.Login(factory, "analyst2.demo");
        var page = await reader.GetFromJsonAsync<JsonElement>("/api/advice?page=1&pageSize=1");
        Assert.Equal(2, page.GetProperty("total").GetInt32());
        Assert.Single(page.GetProperty("items").EnumerateArray());
        var detail = await reader.GetFromJsonAsync<JsonElement>($"/api/advice/{first.GetProperty("id").GetGuid()}");
        Assert.Equal("Sent", detail.GetProperty("status").GetString());
        Assert.Equal("analyst.demo", detail.GetProperty("analystName").GetString());
        Assert.Equal("Demo Marin Norr", detail.GetProperty("engine").GetProperty("dealershipName").GetString());
    }
}
