using DEDKR.DocumentManagement.WebAPI.Entities;
using Microsoft.Data.SqlClient;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Contracts
{
    public interface IDocumentRepository
    {
        Task<long> AddDocumentAsync(
                Document document,
                CancellationToken cancellationToken = default);
    }
}
