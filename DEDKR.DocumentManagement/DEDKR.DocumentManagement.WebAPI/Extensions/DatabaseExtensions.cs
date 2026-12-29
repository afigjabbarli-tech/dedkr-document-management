using DEDKR.DocumentManagement.WebAPI.Common.UnitOfWork.Contracts;
using DEDKR.DocumentManagement.WebAPI.Common.UnitOfWork.Implementations;
using DEDKR.DocumentManagement.WebAPI.Database.Contracts;
using DEDKR.DocumentManagement.WebAPI.Database.Implementations;

namespace DEDKR.DocumentManagement.WebAPI.Extensions
{
    public static class DatabaseExtensions
    {
        public static IServiceCollection AddDatabase(
            this IServiceCollection services)
        {

            // SQL Connection Factory
            services.AddSingleton<
                ISqlConnectionFactory,
                SqlConnectionFactory>();

            // Unit of Work
            services.AddScoped<UnitOfWork>();

            services.AddScoped<IUnitOfWork>(provider =>
                provider.GetRequiredService<UnitOfWork>());

            // SQL Session
            services.AddScoped<ISqlSession>(provider =>
                provider.GetRequiredService<UnitOfWork>());

            return services;
        }
    }
}