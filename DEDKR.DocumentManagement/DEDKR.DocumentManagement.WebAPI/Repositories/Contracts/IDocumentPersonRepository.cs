using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Contracts
{
    public interface IDocumentPersonRepository
    {
        Task AddDocumentPersonAsync(
            DocumentPerson documentPerson,
            CancellationToken cancellationToken = default);
    }
}
