using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts.StorageInstitution;
using DEDKR.DocumentManagement.WebAPI.Repositories.Implementations.StorageInstitution;

namespace DEDKR.DocumentManagement.WebAPI.Extensions
{
    public static class RepositoryExtensions
    {
        public static IServiceCollection AddRepositories(
            this IServiceCollection services)
        {
            services.AddScoped<
                IStorageInstitutionReadRepository,
                StorageInstitutionReadRepository>();

            services.AddScoped<
                IStorageInstitutionWriteRepository,
                StorageInstitutionWriteRepository>();

            return services;
        }
    }
}
