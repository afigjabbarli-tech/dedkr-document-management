using DEDKR.DocumentManagement.WebAPI.DTOs.IssuingAuthorityCategory;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Implementations
{
    public sealed class IssuingAuthorityCategoryService
        : IIssuingAuthorityCategoryService
    {
        private readonly IIssuingAuthorityCategoryRepository
            _issuingAuthorityCategoryRepository;

        public IssuingAuthorityCategoryService(
            IIssuingAuthorityCategoryRepository
                issuingAuthorityCategoryRepository)
        {
            _issuingAuthorityCategoryRepository =
                issuingAuthorityCategoryRepository;
        }

        public async Task<List<IssuingAuthorityCategoryWithCountDTO>>
            GetCategoriesWithAuthorityCountsAsync(
                CancellationToken cancellationToken = default)
        {
            return await _issuingAuthorityCategoryRepository
                .GetCategoriesWithAuthorityCountsAsync(
                    cancellationToken);
        }
    }
}
