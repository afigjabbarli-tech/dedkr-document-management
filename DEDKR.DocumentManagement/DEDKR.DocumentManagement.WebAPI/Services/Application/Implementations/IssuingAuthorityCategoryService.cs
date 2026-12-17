using DEDKR.DocumentManagement.WebAPI.DTOs.IssuingAuthorityCategory;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Implementations
{
    public class IssuingAuthorityCategoryService
        : IIssuingAuthorityCategoryService
    {
        private readonly IIssuingAuthorityCategoryRepository
            _issuingAuthorityCategoryRepository;

        public IssuingAuthorityCategoryService(
            IIssuingAuthorityCategoryRepository issuingAuthorityCategoryRepository)
        {
            _issuingAuthorityCategoryRepository =
                issuingAuthorityCategoryRepository;
        }

        public async Task<List<IssuingAuthorityCategoryOptionDTO>> GetIssuingAuthorityCategoryOptionsAsync(
            CancellationToken cancellationToken = default)
        {
            var issuingAuthorityCategories =
                await _issuingAuthorityCategoryRepository
                    .GetIssuingAuthorityCategoryOptionsAsync(cancellationToken);

            return issuingAuthorityCategories
                .Select(data => new IssuingAuthorityCategoryOptionDTO
                {
                    Id = data.Id,
                    Name = data.Name
                })
                .ToList();
        }
    }
}
