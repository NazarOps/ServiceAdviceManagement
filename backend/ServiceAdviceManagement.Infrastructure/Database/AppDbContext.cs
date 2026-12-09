using Microsoft.EntityFrameworkCore;
using ServiceAdviceManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceAdviceManagement.Infrastructure.Database
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<AdviceEvent> AdviceEvents { get; set; }
        public DbSet<Dealership> Dealerships { get; set; }
        public DbSet<Engine> Engines { get; set; }
        public DbSet<ServiceAdvice> ServiceAdvices { get; set; }
        public DbSet<ServiceReport> ServiceReports { get; set; }
        public DbSet<User> Users { get; set; }

    }
}
