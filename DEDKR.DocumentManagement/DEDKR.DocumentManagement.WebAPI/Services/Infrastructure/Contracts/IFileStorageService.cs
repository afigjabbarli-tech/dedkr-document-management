using DEDKR.DocumentManagement.WebAPI.Models.File;

namespace DEDKR.DocumentManagement.WebAPI.Services.Infrastructure.Contracts
{
    public interface IFileStorageService
    {
        Task<FileUploadResult> SaveAsync(
            FileUploadParameters parameters,
            CancellationToken cancellationToken = default);

        string GetPublicUrl(string storageKey);

        Task DeleteAsync(
            string storageKey,
            CancellationToken cancellationToken = default);
    }
}
