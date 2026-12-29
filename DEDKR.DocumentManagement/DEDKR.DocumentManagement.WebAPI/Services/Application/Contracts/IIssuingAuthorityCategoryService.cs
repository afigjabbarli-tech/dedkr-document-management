using DEDKR.DocumentManagement.WebAPI.DTOs.IssuingAuthorityCategory;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts
{
    public interface IIssuingAuthorityCategoryService
    {
        Task<List<IssuingAuthorityCategoryWithCountDTO>>
            GetCategoriesWithAuthorityCountsAsync(
                CancellationToken cancellationToken = default);
    }
}
