using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Contracts
{
    public interface ILegalEntityRepository
    {
        Task<LegalEntity?> GetLegalEntityByTinAsync(
            string tin,
            CancellationToken cancellationToken = default);

        Task<long> AddLegalEntityAsync(
            LegalEntity legalEntity,
            CancellationToken cancellationToken = default);
    }
}
