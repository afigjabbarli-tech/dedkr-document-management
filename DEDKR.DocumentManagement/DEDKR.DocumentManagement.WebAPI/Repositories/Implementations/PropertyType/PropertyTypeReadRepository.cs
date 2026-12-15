using DEDKR.DocumentManagement.WebAPI.Common.Repositories.Implementations;
using DEDKR.DocumentManagement.WebAPI.Database.Contexts;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts.PropertyType;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Implementations.PropertyType
{
    public class PropertyTypeReadRepository
        : ReadRepository<Entities.PropertyType, Guid, DateTime>,
        IPropertyTypeReadRepository
    {
        public PropertyTypeReadRepository(
            DocumentManagementDbContext documentManagementDbContext)
            : base(documentManagementDbContext)
        {
        }
    }
}
