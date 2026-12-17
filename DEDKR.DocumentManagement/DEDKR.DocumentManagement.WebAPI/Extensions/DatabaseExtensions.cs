using DEDKR.DocumentManagement.WebAPI.Database.Contracts;
using DEDKR.DocumentManagement.WebAPI.Database.Implementations;

namespace DEDKR.DocumentManagement.WebAPI.Extensions
{
    public static class DatabaseExtensions
    {
        public static IServiceCollection AddDatabase(
            this IServiceCollection services)
        {
            services.AddSingleton<
                ISqlConnectionFactory,
                SqlConnectionFactory>();

            return services;
        }
    }
}
