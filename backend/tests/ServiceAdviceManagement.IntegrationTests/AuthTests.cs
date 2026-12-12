using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;
using ServiceAdviceManagement.Infrastructure.Database;

namespace ServiceAdviceManagement.IntegrationTests;

public sealed class AuthTests
{
    [Theory]
    [InlineData("analyst.demo", "Analyst")]
    [InlineData("manager.north", "DealerManager")]
    [InlineData("tech.north", "Technician")]
    [Trait("Krav", "AK-1.1.1")]
    public async Task Login_returns_server_identity(string name, string role)
    {
        using var factory = new ApiFactory();
        await factory.InitializeAsync();
        using var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/login", new { userName = name, password = DemoData.Password });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", json.GetProperty("accessToken").GetString());
        var me = await client.GetFromJsonAsync<JsonElement>("/api/auth/me");
        Assert.Equal(role, me.GetProperty("role").GetString());
        Assert.Equal(name, me.GetProperty("userName").GetString());
        Assert.DoesNotContain("passwordHash", await response.Content.ReadAsStringAsync());
    }

    [Fact, Trait("Krav", "AK-1.1.2")]
    public async Task Invalid_unknown_and_inactive_accounts_receive_same_error()
    {
        using var factory = new ApiFactory();
        await factory.InitializeAsync();
        using var client = factory.CreateClient();
        var bodies = new List<string>();
        foreach (var name in new[] { "analyst.demo", "missing.demo", "inactive.north" })
        {
            var response = await client.PostAsJsonAsync("/api/auth/login", new { userName = name, password = "wrong" });
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
            bodies.Add(problem.GetProperty("title").GetString()!);
        }
        Assert.Single(bodies.Distinct());
    }

    [Fact, Trait("Krav", "AK-1.1.3")]
    public async Task Protected_endpoint_rejects_missing_and_invalid_tokens()
    {
        using var factory = new ApiFactory();
        await factory.InitializeAsync();
        using var client = factory.CreateClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/auth/me")).StatusCode);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "forged");
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/auth/me")).StatusCode);
    }
}
