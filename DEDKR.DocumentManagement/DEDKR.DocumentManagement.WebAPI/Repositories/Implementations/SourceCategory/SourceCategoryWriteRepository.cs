using DEDKR.DocumentManagement.WebAPI.Common.Repositories.Implementations;
using DEDKR.DocumentManagement.WebAPI.Database.Contexts;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts.SourceCategory;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Implementations.SourceCategory
{
    public class SourceCategoryWriteRepository
        : WriteRepository<Entities.SourceCategory, Guid, DateTime>,
          ISourceCategoryWriteRepository
    {
        public SourceCategoryWriteRepository(
            DocumentManagementDbContext documentManagementDbContext)
            : base(documentManagementDbContext) { }
    }
}
