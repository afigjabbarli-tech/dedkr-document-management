using AutoMapper;
using DEDKR.DocumentManagement.WebAPI.DTOs.LegalEntity;
using DEDKR.DocumentManagement.WebAPI.Exceptions.Application;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Implementations
{
    public class LegalEntityService : ILegalEntityService
    {
        private readonly ILegalEntityRepository _legalEntityRepository;
        private readonly IMapper _mapper;

        public LegalEntityService(
            ILegalEntityRepository legalEntityRepository,
            IMapper mapper)
        {
            _legalEntityRepository = legalEntityRepository;
            _mapper = mapper;
        }

        // VÖEN-ə uyğun hüquqi şəxsin məlumatlarını qaytarır.
        public async Task<LegalEntityDetailDTO> GetLegalEntityByTinAsync(
            string tin,
            CancellationToken cancellationToken = default)
        {
            var normalizedTin = tin.Trim();

            var legalEntity = await _legalEntityRepository
                .GetLegalEntityByTinAsync(
                    normalizedTin,
                    cancellationToken);

            if (legalEntity is null)
            {
                throw new NotFoundException(
                    "Daxil edilmiş VÖEN-ə uyğun hüquqi şəxs tapılmadı.");
            }

            return _mapper.Map<LegalEntityDetailDTO>(legalEntity);
        }
    }
}
