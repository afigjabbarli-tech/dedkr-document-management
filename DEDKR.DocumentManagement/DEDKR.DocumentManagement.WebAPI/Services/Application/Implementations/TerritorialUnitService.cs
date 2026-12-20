using DEDKR.DocumentManagement.WebAPI.DTOs.TerritorialUnit;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Implementations
{
    public class TerritorialUnitService
        : ITerritorialUnitService
    {
        private readonly ITerritorialUnitRepository
            _territorialUnitRepository;

        public TerritorialUnitService(
            ITerritorialUnitRepository territorialUnitRepository)
        {
            _territorialUnitRepository =
                territorialUnitRepository;
        }

        public async Task<TerritorialUnitOptionsResponseDTO?>
            GetTerritorialUnitOptionsAsync(
                long? parentId = null,
                CancellationToken cancellationToken = default)
        {
            var response = await _territorialUnitRepository
                .GetTerritorialUnitOptionsAsync(
                    parentId,
                    cancellationToken);

            if (response is null)
            {
                if (parentId is null)
                {
                    throw new InvalidOperationException(
                        "Azərbaycan Respublikasının kök ərazi vahidi tapılmadı.");
                }

                return null;
            }

            response.Labels = response.Options
                .OrderBy(x => x.TypeId)
                .Select(x => x.TypeName)
                .OfType<string>()
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            return response;
        }
    }
}
