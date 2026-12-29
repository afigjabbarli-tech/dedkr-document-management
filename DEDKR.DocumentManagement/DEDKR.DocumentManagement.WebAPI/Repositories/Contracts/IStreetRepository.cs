using DEDKR.DocumentManagement.WebAPI.DTOs.Street;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Contracts
{
    public interface IStreetRepository
    {
        Task<List<StreetOptionDTO>> GetStreetOptionsAsync(
            long regionKod,
            string? search = null,
            CancellationToken cancellationToken = default);
    }
}
