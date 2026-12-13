using DEDKR.DocumentManagement.WebAPI.Common.Repositories.Contracts;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Contracts.StorageInstitution
{
    public interface IStorageInstitutionWriteRepository
        : IWriteRepository<Entities.StorageInstitution, Guid, DateTime>
    {

    }
}
