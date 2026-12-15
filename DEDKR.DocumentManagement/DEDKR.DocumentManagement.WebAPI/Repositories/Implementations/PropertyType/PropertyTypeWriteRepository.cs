using DEDKR.DocumentManagement.WebAPI.Common.Repositories.Implementations;
using DEDKR.DocumentManagement.WebAPI.Database.Contexts;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts.PropertyType;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Implementations.PropertyType
{
    public class PropertyTypeWriteRepository
        : WriteRepository<Entities.PropertyType, Guid, DateTime>,
        IPropertyTypeWriteRepository
    {
        public PropertyTypeWriteRepository(
            DocumentManagementDbContext documentManagementDbContext)
            : base(documentManagementDbContext)
        {
        }
    }
}
