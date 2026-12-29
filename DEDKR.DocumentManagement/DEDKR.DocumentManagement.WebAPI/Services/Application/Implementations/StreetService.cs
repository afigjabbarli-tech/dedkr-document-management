using DEDKR.DocumentManagement.WebAPI.DTOs.Street;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Implementations
{
    public sealed class StreetService(
        IStreetRepository streetRepository)
        : IStreetService
    {
        public async Task<List<StreetOptionDTO>> GetStreetOptionsAsync(
            long regionKod,
            string? search = null,
            CancellationToken cancellationToken = default)
        {
            search = string.IsNullOrWhiteSpace(search)
                ? null
                : search.Trim();

            return await streetRepository.GetStreetOptionsAsync(
                regionKod,
                search,
                cancellationToken);
        }
    }
}