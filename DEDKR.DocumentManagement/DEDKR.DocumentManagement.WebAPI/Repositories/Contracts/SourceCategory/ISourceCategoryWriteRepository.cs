using DEDKR.DocumentManagement.WebAPI.Common.Repositories.Contracts;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Contracts.SourceCategory
{
    public interface ISourceCategoryWriteRepository
        : IWriteRepository<Entities.SourceCategory, Guid, DateTime>
    {

    }
}
