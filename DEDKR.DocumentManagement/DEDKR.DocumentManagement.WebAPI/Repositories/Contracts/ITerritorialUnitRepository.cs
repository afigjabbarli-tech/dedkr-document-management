using DEDKR.DocumentManagement.WebAPI.DTOs.TerritorialUnit;
using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Contracts
{
    public interface ITerritorialUnitRepository
    {
        Task<TerritorialUnitOptionsResponseDTO?>
            GetTerritorialUnitOptionsAsync(
                long? parentId = null,
                CancellationToken cancellationToken = default);

        Task<TerritorialUnit?>
            GetByIdAsync(long territorialUnitId,
            CancellationToken cancellationToken = default);
    }
}
