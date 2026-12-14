using DEDKR.DocumentManagement.WebAPI.Common.Repositories.Contracts;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Contracts.SourceCategory
{
    public interface ISourceCategoryReadRepository
        : IReadRepository<Entities.SourceCategory, Guid, DateTime>
    {

    }
}
