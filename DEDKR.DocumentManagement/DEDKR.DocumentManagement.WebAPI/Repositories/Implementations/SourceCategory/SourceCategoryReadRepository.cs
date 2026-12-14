using DEDKR.DocumentManagement.WebAPI.Common.Repositories.Implementations;
using DEDKR.DocumentManagement.WebAPI.Database.Contexts;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts.SourceCategory;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Implementations.SourceCategory
{
    public class SourceCategoryReadRepository
        : ReadRepository<Entities.SourceCategory, Guid, DateTime>,
          ISourceCategoryReadRepository
    {
        public SourceCategoryReadRepository(
            DocumentManagementDbContext documentManagementDbContext)
            : base(documentManagementDbContext) { }
    }
}
