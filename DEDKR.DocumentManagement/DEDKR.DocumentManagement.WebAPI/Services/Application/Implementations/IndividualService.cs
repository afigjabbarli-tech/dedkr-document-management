using AutoMapper;
using DEDKR.DocumentManagement.WebAPI.DTOs.Individual;
using DEDKR.DocumentManagement.WebAPI.Exceptions.Application;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Implementations
{
    public class IndividualService : IIndividualService
    {
        private readonly IIndividualRepository _individualRepository;
        private readonly IMapper _mapper;

        public IndividualService(
            IIndividualRepository individualRepository,
            IMapper mapper)
        {
            _individualRepository = individualRepository;
            _mapper = mapper;
        }

        // FİN koduna uyğun fiziki şəxsin məlumatlarını qaytarır.
        public async Task<IndividualDetailDTO> GetIndividualByFinAsync(
            string fin,
            CancellationToken cancellationToken = default)
        {
            var normalizedFin = fin.Trim().ToUpperInvariant();

            var individual = await _individualRepository
                .GetIndividualByFinAsync(
                    normalizedFin,
                    cancellationToken);

            if (individual is null)
            {
                throw new NotFoundException(
                    "Daxil edilmiş FİN koduna uyğun fiziki şəxs tapılmadı.");
            }

            return _mapper.Map<IndividualDetailDTO>(individual);
        }
    }
}
