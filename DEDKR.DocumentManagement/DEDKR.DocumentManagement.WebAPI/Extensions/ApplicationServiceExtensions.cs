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
                IIssuingAuthorityService,
                IssuingAuthorityService>();

            //services.AddScoped<
            //    IPropertyTypeService,
            //    PropertyTypeService>();

            services.AddScoped<
                IDocumentTypeService,
                DocumentTypeService>();

            //services.AddScoped<
            //    IDocumentService,
            //    DocumentService>();

            services.AddScoped<
                IPersonTypeService,
                PersonTypeService>();

            services.AddScoped<
                IDocumentTypeFieldService,
                DocumentTypeFieldService>();

            services.AddScoped<IIdentityCardTypeService,
                IdentityCardTypeService>();

            services.AddScoped<IIndividualService, IndividualService>();

            services.AddScoped<ILegalEntityService, LegalEntityService>();

            services.AddScoped<IPropertyTypeService, PropertyTypeService>();

            return services;
        }
    }
}
