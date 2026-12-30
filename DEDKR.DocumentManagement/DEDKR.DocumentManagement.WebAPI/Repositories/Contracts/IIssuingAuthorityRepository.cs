using DEDKR.DocumentManagement.WebAPI.DTOs.IssuingAuthority;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Contracts
{
    public interface IIssuingAuthorityRepository
    {
        Task<List<IssuingAuthorityOptionDTO>>
            GetIssuingAuthorityOptionsAsync(
                CancellationToken cancellationToken = default);
    }
}
