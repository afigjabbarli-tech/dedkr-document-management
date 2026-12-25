using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Contracts
{
    public interface IIssuingAuthorityRepository
    {
        Task<List<IssuingAuthority>> GetOptionsAsync(
            string? search = null,
            CancellationToken cancellationToken = default);
    }
}
