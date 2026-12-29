using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Contracts
{
    public interface IPersonRepository
    {
        Task<long> AddPersonAsync(
            Person person,
            CancellationToken cancellationToken = default);
    }
}