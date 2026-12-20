using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Contracts
{
    public interface IPersonTypeRepository
    {
        Task<PersonType?> GetByIdAsync(
            long personTypeId,
            CancellationToken cancellationToken = default);
    }
}
