using DEDKR.DocumentManagement.WebAPI.Common.Repositories.Contracts;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Contracts.PropertyType
{
    public interface IPropertyTypeReadRepository
        : IReadRepository<Entities.PropertyType, Guid, DateTime>
    {
    }
}
