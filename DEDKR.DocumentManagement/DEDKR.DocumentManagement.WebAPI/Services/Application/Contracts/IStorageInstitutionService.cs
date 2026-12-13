using DEDKR.DocumentManagement.WebAPI.DTOs.StorageInstitution;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts
{
    public interface IStorageInstitutionService
    {
        Task<Guid> CreateStorageInstitutionAsync(StorageInstitutionCreateDTO storageInstitutionCreateDTO,
            CancellationToken cancellationToken);

        Task<StorageInstitutionDetailDTO> GetStorageInstitutionByUidAsync(Guid storageInstitutionUid,
            CancellationToken cancellationToken);

        Task<List<StorageInstitutionSummaryDTO>> GetAllStorageInstitutionsAsync(CancellationToken cancellationToken);

        Task<List<StorageInstitutionOptionDTO>> GetStorageInstitutionOptionsAsync(CancellationToken cancellationToken);

        Task DeleteStorageInstitutionAsync(Guid storageInstitutionUid, CancellationToken cancellationToken);

        Task<StorageInstitutionDetailDTO> UpdateStorageInstitutionAsync(
            Guid storageInstitutionUid,
            StorageInstitutionUpdateDTO storageInstitutionUpdateDTO,
            CancellationToken cancellationToken);
    }
}
