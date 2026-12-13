using DEDKR.DocumentManagement.WebAPI.Mappings.Profiles;

namespace DEDKR.DocumentManagement.WebAPI.Extensions
{
    public static class MappingExtensions
    {
        public static IServiceCollection AddMappings(
            this IServiceCollection services)
        {
            services.AddAutoMapper(
                cfg => { },
                typeof(StorageInstitutionProfile).Assembly);

            return services;
        }
    }
}
