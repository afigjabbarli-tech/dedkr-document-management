using DEDKR.DocumentManagement.WebAPI.Common.Repositories.Implementations;
using DEDKR.DocumentManagement.WebAPI.Database.Contexts;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts.StorageInstitution;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Implementations.StorageInstitution
{
    public class StorageInstitutionWriteRepository
        : WriteRepository<Entities.StorageInstitution, Guid, DateTime>,
          IStorageInstitutionWriteRepository
    {
        public StorageInstitutionWriteRepository(
            DocumentManagementDbContext documentManagementDbContext)
            : base(documentManagementDbContext) { }
    }
}
