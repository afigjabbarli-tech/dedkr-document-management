using DEDKR.DocumentManagement.WebAPI.Common.Repositories.Contracts;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Contracts.StorageInstitution
{
    public interface IStorageInstitutionReadRepository
        : IReadRepository<Entities.StorageInstitution, Guid, DateTime>
    {

    }
}
