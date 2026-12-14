using DEDKR.DocumentManagement.WebAPI.Common.Repositories.Contracts;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Contracts.Source
{
    public interface ISourceReadRepository
        : IReadRepository<Entities.Source, Guid, DateTime>
    {
    }
}
