using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Contracts
{
    public interface IFileMetadataRepository
    {
        Task<long> AddFileMetadataAsync(
            FileMetadata fileMetadata,
            CancellationToken cancellationToken = default);
    }
}
