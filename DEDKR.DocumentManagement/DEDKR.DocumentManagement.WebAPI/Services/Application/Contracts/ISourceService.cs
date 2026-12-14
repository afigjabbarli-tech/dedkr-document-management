using DEDKR.DocumentManagement.WebAPI.DTOs.Source;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts
{
    public interface ISourceService
    {
        Task<Guid> CreateSourceAsync(
            SourceCreateDTO sourceCreateDTO,
            CancellationToken cancellationToken);

        Task<SourceDetailDTO> GetSourceByUidAsync(
            Guid sourceUid,
            CancellationToken cancellationToken);

        Task<List<SourceSummaryDTO>> GetAllSourcesAsync(
            CancellationToken cancellationToken);

        Task<List<SourceOptionDTO>> GetSourceOptionsAsync(
            CancellationToken cancellationToken);

        Task DeleteSourceAsync(
            Guid sourceUid,
            CancellationToken cancellationToken);

        Task<SourceDetailDTO> UpdateSourceAsync(
            Guid sourceUid,
            SourceUpdateDTO sourceUpdateDTO,
            CancellationToken cancellationToken);
    }
}
