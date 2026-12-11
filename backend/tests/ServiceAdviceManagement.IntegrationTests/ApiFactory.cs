using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ServiceAdviceManagement.Infrastructure.Database;
using ServiceAdviceManagement.API;

namespace ServiceAdviceManagement.IntegrationTests;

public sealed class ApiFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection connection = new("Data Source=:memory:");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        connection.Open();
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(new Dictionary<string, string?> {
            ["ConnectionStrings:ServiceAdviceManagementDb"] = "Host=localhost;Database=unused",
            ["Jwt:Key"] = "integration-tests-only-this-key-is-never-used-outside-tests-1234567890",
            ["Demo:Seed"] = "false", ["Database:MigrateOnStartup"] = "false"
            , ["BusinessRules:CalendarTimeZoneId"] = "Europe/Stockholm"
            , ["BusinessRules:MinimumWorkDurationMinutes"] = "0"
            , ["BusinessRules:MetricsPeriod"] = "AllTime"
            , ["BusinessRules:IncludeCancelledInResponseRate"] = "false"
            , ["BusinessRules:TechnicianOpenStatuses:0"] = "Sent"
            , ["BusinessRules:TechnicianOpenStatuses:1"] = "Assigned"
            , ["BusinessRules:TechnicianOpenStatuses:2"] = "InProgress"
        }));
        builder.ConfigureServices(services => {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();
            services.AddDbContext<AppDbContext>(options => options.UseSqlite(connection));
        });
    }

    public async Task InitializeAsync()
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.EnsureCreatedAsync();
        await DemoData.SeedAsync(db);
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing) connection.Dispose();
    }
}
