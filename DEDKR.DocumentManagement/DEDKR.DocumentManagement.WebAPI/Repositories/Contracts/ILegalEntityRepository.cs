using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Contracts
{
    public interface ILegalEntityRepository
    {
        Task<long> AddLegalEntityAsync(
            LegalEntity legalEntity,
            CancellationToken cancellationToken = default);
    }
}
