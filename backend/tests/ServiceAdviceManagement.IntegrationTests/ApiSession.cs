using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using ServiceAdviceManagement.Infrastructure.Database;
using Xunit;

namespace ServiceAdviceManagement.IntegrationTests;

internal static class ApiSession
{
    public static async Task<HttpClient> Login(ApiFactory factory, string name)
    {
        var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/login", new { userName = name, password = DemoData.Password });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var session = await response.Content.ReadFromJsonAsync<JsonElement>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", session.GetProperty("accessToken").GetString());
        return client;
    }

    public static async Task<JsonElement> CreateAdvice(HttpClient analyst, string serial = "DEMO-ENGINE-001")
    {
        var engines = await analyst.GetFromJsonAsync<JsonElement>("/api/engines");
        var engine = engines.EnumerateArray().Single(x => x.GetProperty("serialNumber").GetString() == serial);
        var settings = await analyst.GetFromJsonAsync<JsonElement>("/api/options");
        var response = await analyst.PostAsJsonAsync("/api/advice", new
        {
            engineId = engine.GetProperty("id").GetGuid(),
            title = "Kontrollera demomotorns kylning",
            type = "Inspection",
            priority = "High",
            dueDate = settings.GetProperty("today").GetString(),
            instruction = "Påhittad kontrollinstruktion. Ingen verklig motordata."
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return await response.Content.ReadFromJsonAsync<JsonElement>();
    }
}
