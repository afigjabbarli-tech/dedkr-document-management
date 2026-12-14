using DEDKR.DocumentManagement.WebAPI.Common.Repositories.Implementations;
using DEDKR.DocumentManagement.WebAPI.Database.Contexts;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts.Source;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Implementations.Source
{
    public class SourceReadRepository
        : ReadRepository<Entities.Source, Guid, DateTime>,
        ISourceReadRepository
    {
        public SourceReadRepository(
            DocumentManagementDbContext documentManagementDbContext)
            : base(documentManagementDbContext)
        {
        }
    }
}
