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
                var parent = await _propertyTypeReadRepository
                    .GetByUidAsync(parentUid, false, cancellationToken);

                if (parent is null)
                {
                    throw new NotFoundException(
                        nameof(PropertyType),
                        nameof(PropertyType.ParentUid),
                        parentUid);
                }

                if (parent.ParentUid is not null)
                {
                    throw new BusinessRuleViolationException(
                        "Alt kateqoriyaya yeni alt kateqoriya əlavə edilə bilməz.");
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

        //public async Task<PropertyTypeDetailDTO> UpdatePropertyTypeAsync(
        //    Guid propertyTypeUid,
        //    PropertyTypeUpdateDTO propertyTypeUpdateDTO,
        //    CancellationToken cancellationToken)
        //{

        //}
    }
}
