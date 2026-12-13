using DEDKR.DocumentManagement.WebAPI.Common.Repositories.Implementations;
using DEDKR.DocumentManagement.WebAPI.Database.Contexts;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts.StorageInstitution;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Implementations.StorageInstitution
{
    public class StorageInstitutionReadRepository
        : ReadRepository<Entities.StorageInstitution, Guid, DateTime>,
        IStorageInstitutionReadRepository
    {
        public StorageInstitutionReadRepository(DocumentManagementDbContext documentManagementDbContext)
            : base(documentManagementDbContext) { }
    }
}
