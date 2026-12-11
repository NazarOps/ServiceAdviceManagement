using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ServiceAdviceManagement.Infrastructure.Database;
using ServiceAdviceManagement.Application;

namespace ServiceAdviceManagement.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("ServiceAdviceManagementDb")
                ?? throw new InvalidOperationException("Connection string 'ServiceAdviceManagementDb' not found.");

            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(connectionString));
            services.AddScoped<IStore>(provider => provider.GetRequiredService<AppDbContext>());

            return services;
        }
    }
}
