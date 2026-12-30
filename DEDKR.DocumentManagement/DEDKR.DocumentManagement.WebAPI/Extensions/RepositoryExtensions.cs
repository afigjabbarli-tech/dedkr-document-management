using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using DEDKR.DocumentManagement.WebAPI.Repositories.Implementations;
using DEDKR.DocumentManagement.WebAPI.SpecialFields;

namespace DEDKR.DocumentManagement.WebAPI.Extensions
{
    public static class RepositoryExtensions
    {
        public static IServiceCollection AddRepositories(
            this IServiceCollection services)
        {
            services.AddScoped<IIssuingAuthorityCategoryRepository, IssuingAuthorityCategoryRepository>();
            services.AddScoped<IIssuingAuthorityRepository, IssuingAuthorityRepository>();
            services.AddScoped<IStorageLocationRepository, StorageLocationRepository>();
            services.AddScoped<IDocumentTypeRepository, DocumentTypeRepository>();
            services.AddScoped<ITerritorialUnitRepository, TerritorialUnitRepository>();
            services.AddScoped<IDocumentRepository, DocumentRepository>();
            services.AddScoped<IIndividualRepository, IndividualRepository>();
            services.AddScoped<ILegalEntityRepository, LegalEntityRepository>();
            services.AddScoped<IDocumentPersonRepository, DocumentPersonRepository>();
            services.AddScoped<IPersonTypeRepository, PersonTypeRepository>();
            services.AddScoped<IPropertyDetailRepository, PropertyDetailRepository>();
            services.AddScoped<IPropertyTechnicalDetailRepository, PropertyTechnicalDetailRepository>();
            services.AddScoped<IDocumentTypeFieldRepository, DocumentTypeFieldRepository>();
            services.AddScoped<IIdentityCardTypeRepository, IdentityCardTypeRepository>();
            services.AddScoped<IPropertyTypeRepository, PropertyTypeRepository>();
            services.AddScoped<ISpecialFieldStore, SpecialFieldStore>();
            services.AddScoped<IStreetRepository, StreetRepository>();
            services.AddScoped<IPersonRepository, PersonRepository>();

            services.AddScoped<
                IFileMetadataRepository,
                FileMetadataRepository>();

            services.AddScoped<
                IFileAttachmentRepository,
                FileAttachmentRepository>();

            services.AddScoped<
                ITerritorialUnitRepository,
                TerritorialUnitRepository>();

            services.AddScoped<
                IDocumentTypePropertyTypeRepository,
                DocumentTypePropertyTypeRepository>();

            return services;
        }
    }
}
