using DEDKR.DocumentManagement.WebAPI.DTOs.IssuingAuthority;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Implementations
{
    public class IssuingAuthorityService
        : IIssuingAuthorityService
    {
        private readonly IIssuingAuthorityRepository
            _issuingAuthorityRepository;

        public IssuingAuthorityService(
            IIssuingAuthorityRepository issuingAuthorityRepository)
        {
            _issuingAuthorityRepository =
                issuingAuthorityRepository;
        }

        public async Task<List<IssuingAuthorityOptionDTO>> GetIssuingAuthorityOptionsAsync(
            string? search = null,
            CancellationToken cancellationToken = default)
        {
            var issuingAuthorities =
                await _issuingAuthorityRepository.GetOptionsAsync(
                    search,
                    cancellationToken);

            return issuingAuthorities.Select(x => new IssuingAuthorityOptionDTO
            {
                Id = x.Id,
                CategoryId = x.CategoryId,
                Name = x.Name
            }).ToList();
        }
    }
}
