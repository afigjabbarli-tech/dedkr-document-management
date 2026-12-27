using AutoMapper;
using DEDKR.DocumentManagement.WebAPI.DTOs.IdentityCardType;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Implementations
{
    public class IdentityCardTypeService : IIdentityCardTypeService
    {
        private readonly IIdentityCardTypeRepository _identityCardTypeRepository;
        private readonly IMapper _mapper;

        public IdentityCardTypeService(
            IIdentityCardTypeRepository identityCardTypeRepository,
            IMapper mapper)
        {
            _identityCardTypeRepository = identityCardTypeRepository;
            _mapper = mapper;
        }

        // Şəxsiyyət vəsiqəsinin növlərini seçim siyahısı şəklində qaytarır.
        public async Task<List<IdentityCardTypeOptionDTO>> GetIdentityCardTypeOptionsAsync(
            CancellationToken cancellationToken = default)
        {
            var identityCardTypes = await _identityCardTypeRepository
                .GetIdentityCardTypeOptionsAsync(cancellationToken);

            return _mapper.Map<List<IdentityCardTypeOptionDTO>>(
                identityCardTypes);
        }
    }
}
