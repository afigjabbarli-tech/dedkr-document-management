using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Contracts
{
    public interface IIdentityCardTypeRepository
    {
        Task<List<IdentityCardType>> GetIdentityCardTypeOptionsAsync(
            CancellationToken cancellationToken = default);
    }
}
