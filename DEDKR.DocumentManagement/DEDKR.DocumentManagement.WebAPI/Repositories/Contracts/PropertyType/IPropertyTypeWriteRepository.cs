using DEDKR.DocumentManagement.WebAPI.Common.Repositories.Contracts;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Contracts.PropertyType
{
    public interface IPropertyTypeWriteRepository
        : IWriteRepository<Entities.PropertyType, Guid, DateTime>
    {
    }
}
