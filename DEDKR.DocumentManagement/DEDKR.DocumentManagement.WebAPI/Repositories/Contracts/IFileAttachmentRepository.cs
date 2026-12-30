using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Contracts
{
    public interface IFileAttachmentRepository
    {
        Task<long> AddFileAttachmentAsync(
            FileAttachment fileAttachment,
            CancellationToken cancellationToken = default);
    }
}
