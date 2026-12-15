using AutoMapper;
using AutoMapper.QueryableExtensions;
using DEDKR.DocumentManagement.WebAPI.Common.UnitOfWork.Contracts;
using DEDKR.DocumentManagement.WebAPI.DTOs.PropertyType;
using DEDKR.DocumentManagement.WebAPI.Entities;
using DEDKR.DocumentManagement.WebAPI.Exceptions.Application;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts.PropertyType;
using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;
using Microsoft.EntityFrameworkCore;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Implementations
{
    public class PropertyTypeService : IPropertyTypeService
    {
        private readonly IPropertyTypeReadRepository _propertyTypeReadRepository;
        private readonly IPropertyTypeWriteRepository _propertyTypeWriteRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public PropertyTypeService(
            IPropertyTypeReadRepository propertyTypeReadRepository,
            IPropertyTypeWriteRepository propertyTypeWriteRepository,
            IMapper mapper, IUnitOfWork unitOfWork)
        {
            _propertyTypeReadRepository = propertyTypeReadRepository;
            _propertyTypeWriteRepository = propertyTypeWriteRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> CreatePropertyTypeAsync(
            PropertyTypeCreateDTO propertyTypeCreateDTO,
            CancellationToken cancellationToken)
        {
            if (propertyTypeCreateDTO.parent_uid is Guid parentUid)
            {
                // Check empty parent UID
                if (parentUid == Guid.Empty)
                {
                    throw new BusinessRuleViolationException(
                        "Üst əmlak növünün identifikatoru düzgün deyil.");
                }

                // Check parent existence
                var parent = await _propertyTypeReadRepository
                    .GetByUidAsync(parentUid, false, cancellationToken);

                if (parent is null)
                {
                    throw new NotFoundException(
                        nameof(PropertyType),
                        nameof(PropertyType.Uid),
                        parentUid);
                }

                // Check hierarchy level
                if (parent.ParentUid is not null)
                {
                    throw new BusinessRuleViolationException(
                        "Alt əmlak növünə yeni alt əmlak növü əlavə edilə bilməz.");
                }
            }

            var propertyType = _mapper
                .Map<PropertyType>(propertyTypeCreateDTO);

            var addedPropertyType = await _propertyTypeWriteRepository
                .AddAsync(propertyType, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return addedPropertyType.Uid;
        }

        public async Task<PropertyTypeDetailDTO> GetPropertyTypeByUidAsync(
            Guid propertyTypeUid,
            CancellationToken cancellationToken)
        {
            var propertyType = await _propertyTypeReadRepository
                .GetByUidAsync(propertyTypeUid, false, cancellationToken);

            if (propertyType is null)
            {
                throw new NotFoundException(
                        nameof(PropertyType),
                        nameof(PropertyType.Uid),
                        propertyTypeUid);
            }

            var propertyTypeDetailDTO = _mapper
                .Map<PropertyTypeDetailDTO>(propertyType);

            return propertyTypeDetailDTO;
        }

        public async Task<List<PropertyTypeSummaryDTO>> GetAllPropertyTypesAsync(
            CancellationToken cancellationToken)
        {
            var PropertyTypeSummaryDTOs = await _propertyTypeReadRepository
                .GetAllAsQueryable(false)
                .Select(data => new PropertyType
                {
                    Uid = data.Uid,
                    Name = data.Name,
                    Description = data.Description,
                    DisplayOrder = data.DisplayOrder,
                }).ProjectTo<PropertyTypeSummaryDTO>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);

            return PropertyTypeSummaryDTOs;
        }

        public async Task<List<PropertyTypeOptionDTO>> GetPropertyTypeOptionsAsync(
            CancellationToken cancellationToken)
        {
            var propertyTypeOptionDTOs = await _propertyTypeReadRepository
                .GetAllAsQueryable(false)
                .Select(data => new PropertyType
                {
                    Uid = data.Uid,
                    Name = data.Name
                }).ProjectTo<PropertyTypeOptionDTO>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);

            return propertyTypeOptionDTOs;
        }

        public async Task DeletePropertyTypeAsync(
            Guid propertyTypeUid,
            CancellationToken cancellationToken)
        {
            var propertyType = await _propertyTypeReadRepository
                .GetByUidAsync(propertyTypeUid, true, cancellationToken);

            if (propertyType is null)
            {
                throw new NotFoundException(nameof(PropertyType),
                    nameof(PropertyType.Uid), propertyTypeUid);
            }

            _propertyTypeWriteRepository.Remove(propertyType);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<PropertyTypeDetailDTO> UpdatePropertyTypeAsync(
            Guid propertyTypeUid,
            PropertyTypeUpdateDTO propertyTypeUpdateDTO,
            CancellationToken cancellationToken)
        {
            var existingPropertyType = await _propertyTypeReadRepository
                .GetByUidAsync(propertyTypeUid, true, cancellationToken);

            if (existingPropertyType is null)
            {
                throw new NotFoundException(
                    nameof(PropertyType),
                    nameof(PropertyType.Uid),
                    propertyTypeUid);
            }

            if (propertyTypeUpdateDTO.parent_uid is Guid parentUid)
            {
                // Check empty parent UID
                if (parentUid == Guid.Empty)
                {
                    throw new BusinessRuleViolationException(
                        "Üst əmlak növünün identifikatoru düzgün deyil.");
                }

                // Prevent self-referencing
                if (propertyTypeUid == parentUid)
                {
                    throw new BusinessRuleViolationException(
                        "Əmlak növü özünün üst əmlak növü ola bilməz.");
                }

                // Check parent existence
                var parent = await _propertyTypeReadRepository
                    .GetByUidAsync(parentUid, false, cancellationToken);

                if (parent is null)
                {
                    throw new NotFoundException(
                        nameof(PropertyType),
                        nameof(PropertyType.Uid),
                        parentUid);
                }

                // Check parent hierarchy level
                if (parent.ParentUid is not null)
                {
                    throw new BusinessRuleViolationException(
                        "Alt əmlak növünə yeni alt əmlak növü əlavə edilə bilməz.");
                }

                // Check existing child property types
                var hasChildren = await _propertyTypeReadRepository
                    .GetAllAsQueryable(false)
                    .AnyAsync(
                        data => data.ParentUid == propertyTypeUid,
                        cancellationToken);

                if (hasChildren)
                {
                    throw new BusinessRuleViolationException(
                        "Alt əmlak növləri olan əmlak növü başqa əmlak növünün altına keçirilə bilməz.");
                }
            }

            _mapper.Map(propertyTypeUpdateDTO, existingPropertyType);

            var updatedPropertyType = _propertyTypeWriteRepository
                .Update(existingPropertyType);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var propertyTypeDetailDTO = _mapper
                .Map<PropertyTypeDetailDTO>(updatedPropertyType);

            return propertyTypeDetailDTO;
        }
    }
}
