using AutoMapper;
using AutoMapper.QueryableExtensions;
using DEDKR.DocumentManagement.WebAPI.Common.UnitOfWork.Contracts;
using DEDKR.DocumentManagement.WebAPI.DTOs.SourceCategory;
using DEDKR.DocumentManagement.WebAPI.Entities;
using DEDKR.DocumentManagement.WebAPI.Exceptions.Application;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts.SourceCategory;
using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;
using Microsoft.EntityFrameworkCore;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Implementations
{
    public class SourceCategoryService : ISourceCategoryService
    {
        private readonly ISourceCategoryReadRepository _sourceCategoryReadRepository;
        private readonly ISourceCategoryWriteRepository _sourceCategoryWriteRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        public SourceCategoryService(ISourceCategoryReadRepository sourceCategoryReadRepository,
            ISourceCategoryWriteRepository sourceCategoryWriteRepository,
            IMapper mapper, IUnitOfWork unitOfWork)
        {
            _sourceCategoryReadRepository = sourceCategoryReadRepository;
            _sourceCategoryWriteRepository = sourceCategoryWriteRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> CreateSourceCategoryAsync(
            SourceCategoryCreateDTO sourceCategoryCreateDTO,
            CancellationToken cancellationToken)
        {
            if (sourceCategoryCreateDTO.parent_uid is Guid parentUid)
            {
                // Check empty parent UID
                if (parentUid == Guid.Empty)
                {
                    throw new BusinessRuleViolationException(
                        "Üst kateqoriyanın identifikatoru düzgün deyil.");
                }

                // Check parent existence
                var parent = await _sourceCategoryReadRepository
                    .GetByUidAsync(parentUid, false, cancellationToken);

                if (parent is null)
                {
                    throw new NotFoundException(
                        nameof(SourceCategory),
                        nameof(SourceCategory.Uid),
                        parentUid);
                }

                // Check hierarchy level
                if (parent.ParentUid is not null)
                {
                    throw new BusinessRuleViolationException(
                        "Alt kateqoriyaya yeni alt kateqoriya əlavə edilə bilməz.");
                }
            }

            var sourceCategory = _mapper
                .Map<SourceCategory>(sourceCategoryCreateDTO);

            var addedSourceCategory = await _sourceCategoryWriteRepository
                .AddAsync(sourceCategory, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return addedSourceCategory.Uid;
        }

        public async Task<SourceCategoryDetailDTO> GetSourceCategoryByUidAsync(Guid sourceCategoryUid,
            CancellationToken cancellationToken)
        {
            var sourceCategory = await _sourceCategoryReadRepository
                .GetByUidAsync(sourceCategoryUid, false, cancellationToken);

            if (sourceCategory is null)
            {
                throw new NotFoundException(
                    nameof(SourceCategory),
                    nameof(SourceCategory.Uid),
                    sourceCategoryUid);
            }

            var sourceCategoryDetailDTO = _mapper
                .Map<SourceCategoryDetailDTO>(sourceCategory);

            return sourceCategoryDetailDTO;
        }

        public async Task<List<SourceCategorySummaryDTO>> GetAllSourceCategoriesAsync(
            CancellationToken cancellationToken)
        {
            var sourceCategorySummaryDTOs = await _sourceCategoryReadRepository
                .GetAllAsQueryable(false)
                .Select(data => new SourceCategory
                {
                    Uid = data.Uid,
                    Name = data.Name,
                    Description = data.Description,
                    DisplayOrder = data.DisplayOrder
                })
                .ProjectTo<SourceCategorySummaryDTO>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);

            return sourceCategorySummaryDTOs;
        }

        public async Task<List<SourceCategoryOptionDTO>> GetSourceCategoryOptionsAsync(CancellationToken cancellationToken)
        {
            var sourceCategoryOptionDTOs = await _sourceCategoryReadRepository
                .GetAllAsQueryable(false)
                .Select(data => new SourceCategory
                {
                    Uid = data.Uid,
                    Name = data.Name
                })
                .ProjectTo<SourceCategoryOptionDTO>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);

            return sourceCategoryOptionDTOs;
        }

        public async Task DeleteSourceCategoryAsync(Guid sourceCategoryUid, CancellationToken cancellationToken)
        {
            var sourceCategory = await _sourceCategoryReadRepository
                .GetByUidAsync(sourceCategoryUid, true, cancellationToken);

            if (sourceCategory is null)
            {
                throw new NotFoundException(nameof(SourceCategory),
                    nameof(SourceCategory.Uid), sourceCategoryUid);
            }

            _sourceCategoryWriteRepository.Remove(sourceCategory);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<SourceCategoryDetailDTO> UpdateSourceCategoryAsync(
            Guid sourceCategoryUid,
            SourceCategoryUpdateDTO sourceCategoryUpdateDTO,
            CancellationToken cancellationToken)
        {
            var existingSourceCategory = await _sourceCategoryReadRepository
                .GetByUidAsync(sourceCategoryUid, true, cancellationToken);

            if (existingSourceCategory is null)
            {
                throw new NotFoundException(
                    nameof(SourceCategory),
                    nameof(SourceCategory.Uid),
                    sourceCategoryUid);
            }

            if (sourceCategoryUpdateDTO.parent_uid is Guid parentUid)
            {
                // Check empty parent UID
                if (parentUid == Guid.Empty)
                {
                    throw new BusinessRuleViolationException(
                        "Üst kateqoriyanın identifikatoru düzgün deyil.");
                }

                // Prevent self-referencing
                if (sourceCategoryUid == parentUid)
                {
                    throw new BusinessRuleViolationException(
                        "Kateqoriya özünün üst kateqoriyası ola bilməz.");
                }

                // Check parent existence
                var parent = await _sourceCategoryReadRepository
                    .GetByUidAsync(parentUid, false, cancellationToken);

                if (parent is null)
                {
                    throw new NotFoundException(
                        nameof(SourceCategory),
                        nameof(SourceCategory.Uid),
                        parentUid);
                }

                // Check parent hierarchy level
                if (parent.ParentUid is not null)
                {
                    throw new BusinessRuleViolationException(
                        "Alt kateqoriyaya yeni alt kateqoriya əlavə edilə bilməz.");
                }

                // Check existing child categories
                var hasChildren = await _sourceCategoryReadRepository
                    .GetAllAsQueryable(false)
                    .AnyAsync(
                        data => data.ParentUid == sourceCategoryUid,
                        cancellationToken);

                if (hasChildren)
                {
                    throw new BusinessRuleViolationException(
                        "Alt kateqoriyaları olan kateqoriya başqa kateqoriyanın altına keçirilə bilməz.");
                }
            }

            _mapper.Map(sourceCategoryUpdateDTO, existingSourceCategory);

            var updatedSourceCategory = _sourceCategoryWriteRepository
                .Update(existingSourceCategory);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var sourceCategoryDetailDTO = _mapper
                .Map<SourceCategoryDetailDTO>(updatedSourceCategory);

            return sourceCategoryDetailDTO;
        }
    }
}
