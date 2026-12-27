using DEDKR.DocumentManagement.WebAPI.DTOs.LegalEntity;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts
{
    public interface ILegalEntityService
    {
        Task<LegalEntityDetailDTO> GetLegalEntityByTinAsync(
            string tin,
            CancellationToken cancellationToken = default);
    }
}
