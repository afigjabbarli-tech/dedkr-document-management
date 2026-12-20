using DEDKR.DocumentManagement.WebAPI.DTOs.TerritorialUnit;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts
{
    public interface ITerritorialUnitService
    {
        Task<TerritorialUnitOptionsResponseDTO?>
            GetTerritorialUnitOptionsAsync(
                long? parentId = null,
                CancellationToken cancellationToken = default);
    }
}
