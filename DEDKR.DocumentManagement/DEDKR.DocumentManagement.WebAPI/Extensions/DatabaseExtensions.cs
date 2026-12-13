using DEDKR.DocumentManagement.WebAPI.Database.Contexts;
using DEDKR.DocumentManagement.WebAPI.Database.Interceptors;
using Microsoft.EntityFrameworkCore;

namespace DEDKR.DocumentManagement.WebAPI.Extensions
{
    public static class DatabaseExtensions
    {
        public static IServiceCollection AddDatabase(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var connectionString = configuration
                .GetConnectionString("DocumentManagementConnection")
                ?? throw new InvalidOperationException(
                    "Database connection string is not configured.");

            services.AddScoped<EntityLifecycleInterceptor>();

            services.AddDbContext<DocumentManagementDbContext>(
                (serviceProvider, options) =>
                {
                    options.UseSqlServer(connectionString);

                    options.AddInterceptors(
                        serviceProvider.GetRequiredService<
                            EntityLifecycleInterceptor>());
                });

            return services;
        }
    }
}
