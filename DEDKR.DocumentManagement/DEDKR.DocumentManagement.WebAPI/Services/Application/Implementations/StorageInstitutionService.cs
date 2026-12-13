using AutoMapper;
using AutoMapper.QueryableExtensions;
using DEDKR.DocumentManagement.WebAPI.Common.UnitOfWork.Contracts;
using DEDKR.DocumentManagement.WebAPI.DTOs.StorageInstitution;
using DEDKR.DocumentManagement.WebAPI.Entities;
using DEDKR.DocumentManagement.WebAPI.Exceptions.Application;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts.StorageInstitution;
using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;
using Microsoft.EntityFrameworkCore;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Implementations
{
    public class StorageInstitutionService : IStorageInstitutionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IStorageInstitutionWriteRepository _storageInstitutionWriteRepository;
        private readonly IStorageInstitutionReadRepository _storageInstitutionReadRepository;
        public StorageInstitutionService(IUnitOfWork unitOfWork, IMapper mapper,
            IStorageInstitutionWriteRepository storageInstitutionWriteRepository,
            IStorageInstitutionReadRepository storageInstitutionReadRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _storageInstitutionWriteRepository = storageInstitutionWriteRepository;
            _storageInstitutionReadRepository = storageInstitutionReadRepository;
        }

        public async Task<Guid> CreateStorageInstitutionAsync(StorageInstitutionCreateDTO storageInstitutionCreateDTO,
            CancellationToken cancellationToken)
        {
            var storageInstitution = _mapper.Map<StorageInstitution>(
            storageInstitutionCreateDTO);

            var addedStorageInstitution = await _storageInstitutionWriteRepository
                .AddAsync(storageInstitution, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return addedStorageInstitution.Uid;
        }

        public async Task<StorageInstitutionDetailDTO> GetStorageInstitutionByUidAsync(Guid storageInstitutionUid,
            CancellationToken cancellationToken)
        {
            var storageInstitution = await _storageInstitutionReadRepository
                .GetByUidAsync(storageInstitutionUid, false, cancellationToken);

            if (storageInstitution is null)
            {
                throw new NotFoundException(nameof(StorageInstitution),
                    nameof(StorageInstitution.Uid), storageInstitutionUid);
            }

            var storageInstitutionDetailDTO = _mapper
                .Map<StorageInstitutionDetailDTO>(storageInstitution);

            return storageInstitutionDetailDTO;
        }

        public async Task<List<StorageInstitutionSummaryDTO>> GetAllStorageInstitutionsAsync(CancellationToken cancellationToken)
        {
            var storageInstitutionSummaryDTOs = await _storageInstitutionReadRepository
                .GetAllAsQueryable(false)
                .Select(data => new StorageInstitution
                {
                    Uid = data.Uid,
                    Name = data.Name,
                    ShortName = data.ShortName,
                    Abbreviation = data.Abbreviation,
                    Address = data.Address,
                    PhoneNumber = data.PhoneNumber,
                    Email = data.Email,
                    ActivityStartDate = data.ActivityStartDate,
                    ActivityEndDate = data.ActivityEndDate,
                })
                .ProjectTo<StorageInstitutionSummaryDTO>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);

            return storageInstitutionSummaryDTOs;
        }

        public async Task<List<StorageInstitutionOptionDTO>> GetStorageInstitutionOptionsAsync(CancellationToken cancellationToken)
        {
            var storageInstitutionOptionDTOs = await _storageInstitutionReadRepository
                .GetAllAsQueryable(false)
                .Select(data => new StorageInstitution
                {
                    Uid = data.Uid,
                    Name = data.Name
                }).ProjectTo<StorageInstitutionOptionDTO>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);

            return storageInstitutionOptionDTOs;
        }

        public async Task DeleteStorageInstitutionAsync(Guid storageInstitutionUid, CancellationToken cancellationToken)
        {
            var storageInstitution = await _storageInstitutionReadRepository
                .GetByUidAsync(storageInstitutionUid, true, cancellationToken);

            if (storageInstitution is null)
            {
                throw new NotFoundException(nameof(StorageInstitution),
                    nameof(StorageInstitution.Uid), storageInstitutionUid);
            }

            _storageInstitutionWriteRepository.Remove(storageInstitution);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<StorageInstitutionDetailDTO> UpdateStorageInstitutionAsync(
            Guid storageInstitutionUid,
            StorageInstitutionUpdateDTO storageInstitutionUpdateDTO,
            CancellationToken cancellationToken)
        {
            var existingStorageInstitution = await _storageInstitutionReadRepository
                .GetByUidAsync(storageInstitutionUid, true, cancellationToken);

            if (existingStorageInstitution is null)
            {
                throw new NotFoundException(
                    nameof(StorageInstitution),
                    nameof(StorageInstitution.Uid),
                    storageInstitutionUid);
            }

            _mapper.Map(storageInstitutionUpdateDTO, existingStorageInstitution);

            var updatedStorageInstitution = _storageInstitutionWriteRepository
                .Update(existingStorageInstitution);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var storageInstitutionDetailDTO = _mapper
                .Map<StorageInstitutionDetailDTO>(updatedStorageInstitution);

            return storageInstitutionDetailDTO;
        }
    }
}
