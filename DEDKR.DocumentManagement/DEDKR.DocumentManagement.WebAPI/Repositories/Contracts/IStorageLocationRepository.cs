using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Contracts
{
    public interface IStorageLocationRepository
    {
        Task<List<StorageLocation>> GetStorageLocationOptionsAsync(
            CancellationToken cancellationToken = default);
    }
}
