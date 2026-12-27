using DEDKR.DocumentManagement.WebAPI.DTOs.IssuingAuthority;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Contracts
{
    public interface IIssuingAuthorityRepository
    {
        Task<List<IssuingAuthorityOptionDTO>> GetIssuingAuthorityOptionsAsync(
            long documentTypeId,
            string? search,
            CancellationToken cancellationToken = default);
    }
}
