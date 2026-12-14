using DEDKR.DocumentManagement.WebAPI.Common.Repositories.Contracts;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Contracts.Source
{
    public interface ISourceWriteRepository
        : IWriteRepository<Entities.Source, Guid, DateTime>
    {
    }
}
