using DEDKR.DocumentManagement.WebAPI.DTOs.TerritorialUnit;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts
{
    public interface ITerritorialUnitService
    {
        Task<List<TerritorialUnitOptionDTO>>
            GetTerritorialUnitOptionsAsync(
                string? search = null,
                CancellationToken cancellationToken = default);
    }
}
