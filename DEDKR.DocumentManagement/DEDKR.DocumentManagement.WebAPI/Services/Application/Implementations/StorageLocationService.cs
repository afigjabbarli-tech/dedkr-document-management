using DEDKR.DocumentManagement.WebAPI.DTOs.StorageLocation;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Implementations
{
    public class StorageLocationService : IStorageLocationService
    {
        private readonly IStorageLocationRepository _storageLocationRepository;

        public StorageLocationService(
            IStorageLocationRepository storageLocationRepository)
        {
            _storageLocationRepository = storageLocationRepository;
        }

        public async Task<List<StorageLocationOptionDTO>> GetStorageLocationOptionsAsync(
            CancellationToken cancellationToken = default)
        {
            var storageLocations =
                await _storageLocationRepository
                    .GetStorageLocationOptionsAsync(cancellationToken);

            return storageLocations.Select(data => new StorageLocationOptionDTO
            {
                Id = data.Id,
                Name = data.Name
            }).ToList();
        }
    }
}
