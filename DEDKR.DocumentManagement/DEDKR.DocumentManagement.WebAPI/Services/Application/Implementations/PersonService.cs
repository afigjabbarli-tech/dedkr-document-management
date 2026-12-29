using AutoMapper;
using DEDKR.DocumentManagement.WebAPI.DTOs.Document;
using DEDKR.DocumentManagement.WebAPI.Entities;
using DEDKR.DocumentManagement.WebAPI.Enums;
using DEDKR.DocumentManagement.WebAPI.Exceptions.Application;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Implementations
{
    public sealed class PersonService : IPersonService
    {
        private readonly IPersonRepository _personRepository;
        private readonly IPersonTypeRepository _personTypeRepository;
        private readonly IIdentityCardTypeRepository _identityCardTypeRepository;
        private readonly IIndividualRepository _individualRepository;
        private readonly ILegalEntityRepository _legalEntityRepository;
        private readonly IMapper _mapper;

        public PersonService(
            IPersonRepository personRepository,
            IPersonTypeRepository personTypeRepository,
            IIdentityCardTypeRepository identityCardTypeRepository,
            IIndividualRepository individualRepository,
            ILegalEntityRepository legalEntityRepository,
            IMapper mapper)
        {
            _personRepository = personRepository;
            _personTypeRepository = personTypeRepository;
            _identityCardTypeRepository = identityCardTypeRepository;
            _individualRepository = individualRepository;
            _legalEntityRepository = legalEntityRepository;
            _mapper = mapper;
        }

        public async Task<long> CreatePersonAsync(
            PersonDetailCreateDTO personDetailCreateDTO,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(personDetailCreateDTO);

            var personTypes = await _personTypeRepository
                .GetPersonTypeOptionsAsync(cancellationToken);

            if (!personTypes.Any(personType =>
                personType.PersonTypeId ==
                personDetailCreateDTO.person_type_id))
            {
                throw new NotFoundException(
                    "Şəxs növü tapılmadı.");
            }

            return personDetailCreateDTO.person_type_id switch
            {
                (long)PersonTypeEnum.Individual =>
                    await CreateIndividualAsync(
                        personDetailCreateDTO,
                        cancellationToken),

                (long)PersonTypeEnum.LegalEntity =>
                    await CreateLegalEntityAsync(
                        personDetailCreateDTO,
                        cancellationToken),

                _ => throw new NotSupportedException(
                    "Göstərilən şəxs növü dəstəklənmir.")
            };
        }

        private async Task<long> CreateIndividualAsync(
            PersonDetailCreateDTO personDetailCreateDTO,
            CancellationToken cancellationToken)
        {
            var individualCreateDTO =
                personDetailCreateDTO.individual;

            ArgumentNullException.ThrowIfNull(individualCreateDTO);

            var identityCardTypes = await _identityCardTypeRepository
                .GetIdentityCardTypeOptionsAsync(cancellationToken);

            if (!identityCardTypes.Any(identityCardType =>
                identityCardType.IdentityCardTypeId ==
                individualCreateDTO.identity_card_type_id))
            {
                throw new NotFoundException(
                    "Şəxsiyyət vəsiqəsinin növü tapılmadı.");
            }

            var person = new Person
            {
                PersonTypeId = personDetailCreateDTO.person_type_id
            };

            var personId = await _personRepository
                .AddPersonAsync(person, cancellationToken);

            var individual =
                _mapper.Map<Individual>(individualCreateDTO);

            individual.PersonId = personId;
            individual.PersonTypeId = person.PersonTypeId;

            await _individualRepository.AddIndividualAsync(
                individual,
                cancellationToken);

            return personId;
        }

        private async Task<long> CreateLegalEntityAsync(
            PersonDetailCreateDTO personDetailCreateDTO,
            CancellationToken cancellationToken)
        {
            var legalEntityCreateDTO =
                personDetailCreateDTO.legal_entity;

            ArgumentNullException.ThrowIfNull(legalEntityCreateDTO);

            var person = new Person
            {
                PersonTypeId = personDetailCreateDTO.person_type_id
            };

            var personId = await _personRepository
                .AddPersonAsync(person, cancellationToken);

            var legalEntity =
                _mapper.Map<LegalEntity>(legalEntityCreateDTO);

            legalEntity.PersonId = personId;
            legalEntity.PersonTypeId = person.PersonTypeId;

            await _legalEntityRepository.AddLegalEntityAsync(
                legalEntity,
                cancellationToken);

            return personId;
        }
    }
}