using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ServiceAdviceManagement.Domain.Entities;

namespace ServiceAdviceManagement.Infrastructure.Database;

public static class DemoData
{
    // Public, fictional training accounts. Never reuse these credentials elsewhere.
    public const string Password = "Demo-Service-2026!";
    public static readonly Guid NorthId = Guid.Parse("10000000-0000-0000-0000-000000000001");
    public static readonly Guid SouthId = Guid.Parse("10000000-0000-0000-0000-000000000002");

    public static async Task SeedAsync(AppDbContext db, CancellationToken ct = default)
    {
        foreach (var dealer in new[] {
            new Dealership { Id = NorthId, Name = "Demo Marin Norr" },
            new Dealership { Id = SouthId, Name = "Demo Marin Söder" } })
            if (!await db.Dealerships.AnyAsync(x => x.Id == dealer.Id, ct)) db.Dealerships.Add(dealer);

        var accounts = new (string Name, string Role, Guid? Dealer, bool Active)[] {
            ("analyst.demo", "Analyst", null, true), ("analyst2.demo", "Analyst", null, true),
            ("manager.north", "DealerManager", NorthId, true),
            ("tech.north", "Technician", NorthId, true), ("tech2.north", "Technician", NorthId, true),
            ("inactive.north", "Technician", NorthId, false),
            ("manager.south", "DealerManager", SouthId, true),
            ("tech.south", "Technician", SouthId, true)
        };
        var hasher = new PasswordHasher<User>();
        foreach (var account in accounts)
        {
            if (await db.Users.AnyAsync(x => x.UserName == account.Name, ct)) continue;
            var user = new User
            {
                Id = Guid.NewGuid(),
                UserName = account.Name,
                Role = account.Role,
                DealershipId = account.Dealer,
                IsActive = account.Active
            };
            user.PasswordHash = hasher.HashPassword(user, Password);
            db.Users.Add(user);
        }
        for (var index = 1; index <= 4; index++)
        {
            var serial = $"DEMO-ENGINE-{index:000}";
            if (await db.Engines.AnyAsync(x => x.SerialNumber == serial, ct)) continue;
            db.Engines.Add(new Engine
            {
                Id = Guid.NewGuid(),
                SerialNumber = serial,
                Model = index % 2 == 0 ? "Demo D6" : "Demo D4",
                OperationalHours = index * 120,
                DealershipId = index <= 2 ? NorthId : SouthId,
                Version = Guid.NewGuid()
            });
        }
        await db.SaveChangesAsync(ct);
    }
}
