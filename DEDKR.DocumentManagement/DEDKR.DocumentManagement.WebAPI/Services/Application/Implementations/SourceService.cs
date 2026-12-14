using AutoMapper;
using AutoMapper.QueryableExtensions;
using DEDKR.DocumentManagement.WebAPI.Common.UnitOfWork.Contracts;
using DEDKR.DocumentManagement.WebAPI.DTOs.Source;
using DEDKR.DocumentManagement.WebAPI.DTOs.SourceCategory;
using DEDKR.DocumentManagement.WebAPI.Entities;
using DEDKR.DocumentManagement.WebAPI.Exceptions.Application;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts.Source;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts.SourceCategory;
using DEDKR.DocumentManagement.WebAPI.Repositories.Implementations.SourceCategory;
using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;
using Microsoft.EntityFrameworkCore;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Implementations
{
    public class SourceService : ISourceService
    {
        private readonly ISourceReadRepository _sourceReadRepository;
        private readonly ISourceWriteRepository _sourceWriteRepository;
        private readonly ISourceCategoryReadRepository _sourceCategoryReadRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public SourceService(ISourceReadRepository sourceReadRepository,
            ISourceWriteRepository sourceWriteRepository,
            ISourceCategoryReadRepository sourceCategoryReadRepository,
            IMapper mapper, IUnitOfWork unitOfWork)
        {
            _sourceReadRepository = sourceReadRepository;
            _sourceWriteRepository = sourceWriteRepository;
            _sourceCategoryReadRepository = sourceCategoryReadRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> CreateSourceAsync(SourceCreateDTO sourceCreateDTO,
            CancellationToken cancellationToken)
        {
            var sourceCategory = await _sourceCategoryReadRepository
                .GetByUidAsync(sourceCreateDTO.source_category_uid,
                false, cancellationToken);

            if (sourceCategory is null)
            {
                throw new NotFoundException(
                    nameof(SourceCategory),
                    nameof(SourceCategory.Uid),
                    sourceCreateDTO.source_category_uid);
            }

            var source = _mapper
                .Map<Source>(sourceCreateDTO);

            var addedSource = await _sourceWriteRepository
                .AddAsync(source, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return addedSource.Uid;
        }

        public async Task<SourceDetailDTO> GetSourceByUidAsync(Guid sourceUid,
            CancellationToken cancellationToken)
        {
            var source = await _sourceReadRepository
                .GetByUidAsync(sourceUid, false, cancellationToken);

            if (source is null)
            {
                throw new NotFoundException(
                    nameof(Source),
                    nameof(Source.Uid),
                    sourceUid);
            }

            var sourceDetailDTO = _mapper.Map<SourceDetailDTO>(source);

            return sourceDetailDTO;
        }

        public async Task<List<SourceSummaryDTO>> GetAllSourcesAsync(
            CancellationToken cancellationToken)
        {
            var sourceSummaryDTOs = await _sourceReadRepository
                .GetAllAsQueryable(false)
                .Select(data => new Source
                {
                    Uid = data.Uid,
                    Name = data.Name,
                    ShortName = data.ShortName,
                    Abbreviation = data.Abbreviation,
                    ActivityStartDate = data.ActivityStartDate,
                    ActivityEndDate = data.ActivityEndDate,
                    ActivityPeriodNote = data.ActivityPeriodNote,
                }).ProjectTo<SourceSummaryDTO>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);

            return sourceSummaryDTOs;
        }

        public async Task<List<SourceOptionDTO>> GetSourceOptionsAsync(
            CancellationToken cancellationToken)
        {
            var sourceOptionDTOs = await _sourceReadRepository
                .GetAllAsQueryable(false)
                .Select(data => new Source
                {
                    Uid = data.Uid,
                    Name = data.Name
                }).ProjectTo<SourceOptionDTO>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);

            return sourceOptionDTOs;
        }

        public async Task DeleteSourceAsync(Guid sourceUid,
            CancellationToken cancellationToken)
        {
            var source = await _sourceReadRepository
                .GetByUidAsync(sourceUid, true, cancellationToken);

            if (source is null)
            {
                throw new NotFoundException(
                    nameof(Source),
                    nameof(Source.Uid),
                    sourceUid);
            }

            _sourceWriteRepository.Remove(source);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<SourceDetailDTO> UpdateSourceAsync(
            Guid sourceUid,
            SourceUpdateDTO sourceUpdateDTO,
            CancellationToken cancellationToken)
        {
            var existingSource = await _sourceReadRepository
                .GetByUidAsync(sourceUid, true, cancellationToken);

            if(existingSource is null)
            {
                throw new NotFoundException(
                    nameof(Source),
                    nameof(Source.Uid),
                    sourceUid);
            }

            var sourceCategory = await _sourceCategoryReadRepository
                .GetByUidAsync(
                    sourceUpdateDTO.source_category_uid,
                    false,
                    cancellationToken);

            if (sourceCategory is null)
            {
                throw new NotFoundException(
                    nameof(SourceCategory),
                    nameof(SourceCategory.Uid),
                    sourceUpdateDTO.source_category_uid);
            }

            _mapper.Map(sourceUpdateDTO, existingSource);

            var updatedSource = _sourceWriteRepository
                .Update(existingSource);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var sourceDetailDTO = _mapper
                .Map<SourceDetailDTO>(updatedSource);

            return sourceDetailDTO;
        }
    }
}