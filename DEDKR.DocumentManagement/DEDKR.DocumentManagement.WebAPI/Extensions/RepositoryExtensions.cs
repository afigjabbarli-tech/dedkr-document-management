using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using DEDKR.DocumentManagement.WebAPI.Repositories.Implementations;

namespace DEDKR.DocumentManagement.WebAPI.Extensions
{
    public static class RepositoryExtensions
    {
        public static IServiceCollection AddRepositories(
            this IServiceCollection services)
        {
            services.AddScoped<
                IIssuingAuthorityCategoryRepository,
                IssuingAuthorityCategoryRepository>();

            services.AddScoped<
                IIssuingAuthorityRepository,
                IssuingAuthorityRepository>();

            services.AddScoped<
                IStorageLocationRepository,
                StorageLocationRepository>();

            services.AddScoped<
                IPropertyTypeRepository,
                PropertyTypeRepository>();

            services.AddScoped<
                IDocumentTypeRepository, 
                DocumentTypeRepository>();

            return services;
        }
    }
}
