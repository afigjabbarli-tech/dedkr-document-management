using AutoMapper;
using DEDKR.DocumentManagement.WebAPI.DTOs.PersonType;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Implementations
{
    public class PersonTypeService : IPersonTypeService
    {
        private readonly IPersonTypeRepository _personTypeRepository;
        private readonly IMapper _mapper;

        public PersonTypeService(
            IPersonTypeRepository personTypeRepository,
            IMapper mapper)
        {
            _personTypeRepository = personTypeRepository;
            _mapper = mapper;
        }

        public async Task<List<PersonTypeOptionDTO>> GetPersonTypeOptionsAsync(
            CancellationToken cancellationToken = default)
        {
            var personTypes = await _personTypeRepository
                .GetPersonTypeOptionsAsync(cancellationToken);

            return _mapper.Map<List<PersonTypeOptionDTO>>(personTypes);
        }
    }
}
