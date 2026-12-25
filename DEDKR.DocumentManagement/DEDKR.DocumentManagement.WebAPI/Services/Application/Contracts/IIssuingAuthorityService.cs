using DEDKR.DocumentManagement.WebAPI.DTOs.IssuingAuthority;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts
{
    public interface IIssuingAuthorityService
    {
        Task<List<IssuingAuthorityOptionDTO>> GetIssuingAuthorityOptionsAsync(
            string? search = null,
            CancellationToken cancellationToken = default);
    }
}
