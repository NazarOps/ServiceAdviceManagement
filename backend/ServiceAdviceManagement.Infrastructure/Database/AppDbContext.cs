using Microsoft.EntityFrameworkCore;
using ServiceAdviceManagement.Domain.Entities;
using ServiceAdviceManagement.Application;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceAdviceManagement.Infrastructure.Database
{
    public class AppDbContext : DbContext, IStore
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<AdviceEvent> AdviceEvents { get; set; }
        public DbSet<Dealership> Dealerships { get; set; }
        public DbSet<Engine> Engines { get; set; }
        public DbSet<ServiceAdvice> ServiceAdvices { get; set; }
        public DbSet<ServiceReport> ServiceReports { get; set; }
        public DbSet<User> Users { get; set; }

        IQueryable<ServiceAdvice> IStore.Advice => ServiceAdvices;
        IQueryable<Engine> IStore.Engines => Engines;
        IQueryable<User> IStore.Users => Users;
        IQueryable<Dealership> IStore.Dealerships => Dealerships;
        IQueryable<ServiceReport> IStore.Reports => ServiceReports;
        IQueryable<AdviceEvent> IStore.Events => AdviceEvents;
        void IStore.Add<T>(T entity) => Set<T>().Add(entity);
        public async Task SaveAsync(CancellationToken cancellationToken)
        {
            try { await SaveChangesAsync(cancellationToken); }
            catch (DbUpdateConcurrencyException)
            {
                throw new RequestException(409, "Rådet har ändrats. Ladda om och försök igen.");
            }
            catch (DbUpdateException ex) when (ex.InnerException is Npgsql.PostgresException { SqlState: "23505" })
            {
                throw new RequestException(409, "Uppgiften har redan sparats. Ladda om rådet.");
            }
        }

        protected override void OnModelCreating(ModelBuilder model)
        {
            model.Entity<User>().Property(x => x.IsActive).HasColumnName("isActive");
            model.Entity<User>().HasIndex(x => x.UserName).IsUnique();
            model.Entity<User>().HasOne<Dealership>().WithMany().HasForeignKey(x => x.DealershipId).OnDelete(DeleteBehavior.Restrict);
            model.Entity<Engine>().HasIndex(x => x.SerialNumber).IsUnique();
            model.Entity<Engine>().Property(x => x.Version).IsConcurrencyToken();
            model.Entity<Engine>().HasOne<Dealership>().WithMany().HasForeignKey(x => x.DealershipId).OnDelete(DeleteBehavior.Restrict);
            var advice = model.Entity<ServiceAdvice>();
            advice.Property(x => x.Version).IsConcurrencyToken();
            advice.HasIndex(x => new { x.DealershipId, x.Status });
            advice.HasOne<Engine>().WithMany().HasForeignKey(x => x.EngineId).OnDelete(DeleteBehavior.Restrict);
            advice.HasOne<Dealership>().WithMany().HasForeignKey(x => x.DealershipId).OnDelete(DeleteBehavior.Restrict);
            advice.HasOne<User>().WithMany().HasForeignKey(x => x.AnalystId).OnDelete(DeleteBehavior.Restrict);
            advice.HasOne<User>().WithMany().HasForeignKey(x => x.AssignedTechnicianId).OnDelete(DeleteBehavior.Restrict);
            advice.HasOne<User>().WithMany().HasForeignKey(x => x.ClosedById).OnDelete(DeleteBehavior.Restrict);
            model.Entity<ServiceReport>().HasIndex(x => x.ServiceAdviceId).IsUnique();
            model.Entity<ServiceReport>().HasOne<ServiceAdvice>().WithOne().HasForeignKey<ServiceReport>(x => x.ServiceAdviceId).OnDelete(DeleteBehavior.Restrict);
            model.Entity<ServiceReport>().HasOne<User>().WithMany().HasForeignKey(x => x.ReportedById).OnDelete(DeleteBehavior.Restrict);
            model.Entity<AdviceEvent>().HasOne<ServiceAdvice>().WithMany().HasForeignKey(x => x.ServiceAdviceId).OnDelete(DeleteBehavior.Restrict);
            model.Entity<AdviceEvent>().HasOne<User>().WithMany().HasForeignKey(x => x.ActorId).OnDelete(DeleteBehavior.Restrict);
        }

    }
}
