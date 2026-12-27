using DEDKR.DocumentManagement.WebAPI.MappingProfiles;

namespace DEDKR.DocumentManagement.WebAPI.Extensions
{
    public static class MappingExtensions
    {
        public static IServiceCollection AddMappings(
            this IServiceCollection services)
        {
            services.AddAutoMapper(
                cfg => { },
                typeof(DocumentProfile).Assembly);

            return services;
        }
    }
}
