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
                IIssuingAuthorityCategoryService,
                IssuingAuthorityCategoryService>();

            services.AddScoped<
                IIssuingAuthorityService,
                IssuingAuthorityService>();

            services.AddScoped<
                IStorageLocationService,
                StorageLocationService>();

            services.AddScoped<
                IPropertyTypeService,
                PropertyTypeService>();

            services.AddScoped<
                IDocumentTypeService,
                DocumentTypeService>();

            services.AddScoped<
                ITerritorialUnitService,
                TerritorialUnitService>();

            services.AddScoped<
                IDocumentService,
                DocumentService>();

            services.AddScoped<
    IDocumentTypeFieldService,
    DocumentTypeFieldService>();

            return services;
        }
    }
}
