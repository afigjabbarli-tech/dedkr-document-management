using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Contracts
{
    public interface ILegalEntityRepository
    {
        Task<LegalEntity?> GetLegalEntityByTinAsync(
            string tin,
            CancellationToken cancellationToken = default);
    }
}
