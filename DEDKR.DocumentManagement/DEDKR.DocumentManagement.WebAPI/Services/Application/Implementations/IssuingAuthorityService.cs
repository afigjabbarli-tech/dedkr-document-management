using DEDKR.DocumentManagement.WebAPI.DTOs.IssuingAuthority;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Implementations
{
    public class IssuingAuthorityService : IIssuingAuthorityService
    {
        private readonly IIssuingAuthorityRepository _issuingAuthorityRepository;

        public IssuingAuthorityService(
            IIssuingAuthorityRepository issuingAuthorityRepository)
        {
            _issuingAuthorityRepository = issuingAuthorityRepository;
        }

        // Seçilmiş sənəd növünə uyğun sənədi verən qurumları qaytarır.
        public async Task<List<IssuingAuthorityOptionDTO>> GetIssuingAuthorityOptionsAsync(
            long documentTypeId,
            string? search,
            CancellationToken cancellationToken = default)
        {
            return await _issuingAuthorityRepository
                .GetIssuingAuthorityOptionsAsync(
                    documentTypeId,
                    search,
                    cancellationToken);
        }
    }
}
