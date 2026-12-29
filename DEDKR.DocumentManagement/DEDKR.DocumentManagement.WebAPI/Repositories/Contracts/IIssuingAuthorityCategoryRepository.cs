using DEDKR.DocumentManagement.WebAPI.DTOs.IssuingAuthorityCategory;
using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Contracts
{
    public interface IIssuingAuthorityCategoryRepository
    {
        Task<List<IssuingAuthorityCategory>> GetIssuingAuthorityCategoryOptionsAsync(
            CancellationToken cancellationToken = default);

        Task<List<IssuingAuthorityCategoryWithCountDTO>>
            GetCategoriesWithAuthorityCountsAsync(
                CancellationToken cancellationToken = default);
    }
}
