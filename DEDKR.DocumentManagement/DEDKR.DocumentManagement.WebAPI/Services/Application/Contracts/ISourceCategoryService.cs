using DEDKR.DocumentManagement.WebAPI.DTOs.SourceCategory;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts
{
    public interface ISourceCategoryService
    {
        Task<Guid> CreateSourceCategoryAsync(SourceCategoryCreateDTO sourceCategoryCreateDTO,
            CancellationToken cancellationToken);

        Task<SourceCategoryDetailDTO> GetSourceCategoryByUidAsync(Guid sourceCategoryUid,
            CancellationToken cancellationToken);

        Task<List<SourceCategorySummaryDTO>> GetAllSourceCategoriesAsync(
            CancellationToken cancellationToken);

        Task<List<SourceCategoryOptionDTO>> GetSourceCategoryOptionsAsync(
            CancellationToken cancellationToken);

        Task DeleteSourceCategoryAsync(Guid sourceCategoryUid, CancellationToken cancellationToken);

        Task<SourceCategoryDetailDTO> UpdateSourceCategoryAsync(
            Guid sourceCategoryUid,
            SourceCategoryUpdateDTO sourceCategoryUpdateDTO,
            CancellationToken cancellationToken);
    }
}
