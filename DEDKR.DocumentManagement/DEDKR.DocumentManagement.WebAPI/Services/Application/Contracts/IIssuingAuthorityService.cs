using DEDKR.DocumentManagement.WebAPI.DTOs.IssuingAuthority;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts
{
    public interface IIssuingAuthorityService
    {
        Task<List<IssuingAuthorityOptionDTO>> GetIssuingAuthorityOptionsAsync(
            long documentTypeId,
            string? search,
            CancellationToken cancellationToken = default);
    }
}
