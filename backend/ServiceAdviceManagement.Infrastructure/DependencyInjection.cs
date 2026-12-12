using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ServiceAdviceManagement.Infrastructure.Database;
using ServiceAdviceManagement.Application;
using ServiceAdviceManagement.Application.Abstractions;
using ServiceAdviceManagement.Infrastructure.Authentication;

namespace ServiceAdviceManagement.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options =>
            {
                var connectionString = configuration.GetConnectionString("ServiceAdviceManagementDb")
                    ?? throw new InvalidOperationException("Connection string 'ServiceAdviceManagementDb' not found.");
                options.UseNpgsql(connectionString);
            });
            services.AddScoped<IStore>(provider => provider.GetRequiredService<AppDbContext>());
            services.AddSingleton<IPasswordVerifier, PasswordVerifier>();

            return services;
        }
    }
}
