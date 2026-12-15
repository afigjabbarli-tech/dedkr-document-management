using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts.PropertyType;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts.Source;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts.SourceCategory;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts.StorageInstitution;
using DEDKR.DocumentManagement.WebAPI.Repositories.Implementations.PropertyType;
using DEDKR.DocumentManagement.WebAPI.Repositories.Implementations.Source;
using DEDKR.DocumentManagement.WebAPI.Repositories.Implementations.SourceCategory;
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

            services.AddScoped<
                ISourceCategoryReadRepository,
                SourceCategoryReadRepository>();

            services.AddScoped<
                ISourceCategoryWriteRepository,
                SourceCategoryWriteRepository>();

            services.AddScoped<
                ISourceReadRepository,
                SourceReadRepository>();

            services.AddScoped<
                ISourceWriteRepository,
                SourceWriteRepository>();

            services.AddScoped<IPropertyTypeReadRepository, PropertyTypeReadRepository>();

            services.AddScoped<IPropertyTypeWriteRepository, PropertyTypeWriteRepository>();

            return services;
        }
    }
}
