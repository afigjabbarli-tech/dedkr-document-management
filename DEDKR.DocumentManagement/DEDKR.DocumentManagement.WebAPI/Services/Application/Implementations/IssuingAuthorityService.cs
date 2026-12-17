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
            CancellationToken cancellationToken = default)
        {
            var issuingAuthorities =
                await _issuingAuthorityRepository
                    .GetIssuingAuthorityOptionsAsync(cancellationToken);

            return issuingAuthorities
                .Select(data => new IssuingAuthorityOptionDTO
                {
                    Id = data.Id,
                    CategoryId = data.CategoryId,
                    Name = data.Name
                })
                .ToList();
        }
    }
}
