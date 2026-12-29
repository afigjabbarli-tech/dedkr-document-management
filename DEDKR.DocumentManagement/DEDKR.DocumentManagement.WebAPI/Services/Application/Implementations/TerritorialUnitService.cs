using DEDKR.DocumentManagement.WebAPI.DTOs.TerritorialUnit;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Implementations
{
    public sealed class TerritorialUnitService(
        ITerritorialUnitRepository territorialUnitRepository)
        : ITerritorialUnitService
    {
        public async Task<List<TerritorialUnitOptionDTO>>
            GetTerritorialUnitOptionsAsync(
                string? search = null,
                CancellationToken cancellationToken = default)
        {
            search = string.IsNullOrWhiteSpace(search)
                ? null
                : search.Trim();

            return await territorialUnitRepository
                .GetTerritorialUnitOptionsAsync(
                    search,
                    cancellationToken);
        }
    }
}
