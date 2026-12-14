using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;
using DEDKR.DocumentManagement.WebAPI.Services.Application.Implementations;

namespace DEDKR.DocumentManagement.WebAPI.Extensions
{
    public static class ApplicationServiceExtensions
    {
        public static IServiceCollection AddApplicationServices(
            this IServiceCollection services)
        {
            services.AddScoped<
                IStorageInstitutionService,
                StorageInstitutionService>();

            services.AddScoped<
                ISourceCategoryService,
                SourceCategoryService>();

            return services;
        }
    }
}
