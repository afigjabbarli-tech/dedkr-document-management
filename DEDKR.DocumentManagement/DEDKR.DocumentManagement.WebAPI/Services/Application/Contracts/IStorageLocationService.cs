using DEDKR.DocumentManagement.WebAPI.DTOs.StorageLocation;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts
{
    public interface IStorageLocationService
    {
        Task<List<StorageLocationOptionDTO>> GetStorageLocationOptionsAsync(
            CancellationToken cancellationToken = default);
    }
}
