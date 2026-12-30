using DEDKR.DocumentManagement.WebAPI.DTOs.IssuingAuthority;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts
{
    public interface IIssuingAuthorityService
    {
        Task<List<IssuingAuthorityOptionDTO>>
            GetIssuingAuthorityOptionsAsync(
                CancellationToken cancellationToken = default);
    }
}
