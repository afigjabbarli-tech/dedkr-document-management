using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;
using DEDKR.DocumentManagement.WebAPI.Services.Application.Implementations;
using DEDKR.DocumentManagement.WebAPI.SpecialFields;

namespace DEDKR.DocumentManagement.WebAPI.Extensions
{
    public static class ApplicationServiceExtensions
    {
        public static IServiceCollection AddApplicationServices(
            this IServiceCollection services)
        {

            services.AddScoped<IIssuingAuthorityService, IssuingAuthorityService>();
            services.AddScoped<IDocumentTypeService, DocumentTypeService>();
            services.AddScoped<IPersonTypeService, PersonTypeService>();
            services.AddScoped<IDocumentTypeFieldService, DocumentTypeFieldService>();
            services.AddScoped<IIdentityCardTypeService, IdentityCardTypeService>();
            services.AddScoped<IIndividualService, IndividualService>();
            services.AddScoped<ILegalEntityService, LegalEntityService>();
            services.AddScoped<IPropertyTypeService, PropertyTypeService>();
            services.AddScoped<ISpecialFieldService, SpecialFieldService>();
            services.AddScoped<IStreetService, StreetService>();
            services.AddScoped<
                IIssuingAuthorityCategoryService,
                IssuingAuthorityCategoryService>();

            services.AddScoped<
                ITerritorialUnitService,
                TerritorialUnitService>();

            services.AddScoped<
                IDocumentService, DocumentService>();

            services.AddScoped<IPersonService, PersonService>();

            // Property Service
            services.AddScoped<IPropertyService, PropertyService>();

            return services;
        }
    }
}
