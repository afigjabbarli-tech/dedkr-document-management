using DEDKR.DocumentManagement.WebAPI.DTOs.TerritorialUnit;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Contracts
{
    public interface ITerritorialUnitRepository
    {
        Task<TerritorialUnitOptionsResponseDTO?>
            GetTerritorialUnitOptionsAsync(
                long? parentId = null,
                CancellationToken cancellationToken = default);
    }
}
