using DEDKR.DocumentManagement.WebAPI.Common.Repositories.Implementations;
using DEDKR.DocumentManagement.WebAPI.Database.Contexts;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts.Source;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Implementations.Source
{
    public class SourceWriteRepository
        : WriteRepository<Entities.Source, Guid, DateTime>,
        ISourceWriteRepository
    {
        public SourceWriteRepository(
            DocumentManagementDbContext documentManagementDbContext)
            : base(documentManagementDbContext)
        {
        }
    }
}
