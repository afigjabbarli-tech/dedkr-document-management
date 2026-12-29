using DEDKR.DocumentManagement.WebAPI.DTOs.TerritorialUnit;
using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Contracts
{
    public interface ITerritorialUnitRepository
    {
        Task<List<TerritorialUnitOptionDTO>>
            GetTerritorialUnitOptionsAsync(
                string? search = null,
                CancellationToken cancellationToken = default);
    }
}
