using DEDKR.DocumentManagement.WebAPI.DTOs.Document;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts
{
    public interface IDocumentService
    {
        Task<long> CreateDocumentAsync(
            DocumentCreateDTO documentCreateDTO,
            CancellationToken cancellationToken);
    }
}
