using ServiceAdviceManagement.IntegrationTests;

namespace ServiceAdviceManagement.SmokeHost;

public static class Program
{
    public static async Task Main()
    {
        using var factory = new ApiFactory();
        factory.UseKestrel(5208);
        await factory.InitializeAsync();
        Console.WriteLine("Isolated browser-test API ready at http://127.0.0.1:5208. Data is discarded on exit.");
        await Task.Delay(Timeout.InfiniteTimeSpan);
    }
}
