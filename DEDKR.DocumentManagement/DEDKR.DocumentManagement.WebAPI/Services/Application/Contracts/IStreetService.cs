using DEDKR.DocumentManagement.WebAPI.DTOs.Street;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts
{
    public interface IStreetService
    {
        Task<List<StreetOptionDTO>> GetStreetOptionsAsync(
            long regionKod,
            string? search = null,
            CancellationToken cancellationToken = default);
    }
}
