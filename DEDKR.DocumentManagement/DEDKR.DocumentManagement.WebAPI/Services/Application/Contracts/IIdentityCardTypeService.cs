using DEDKR.DocumentManagement.WebAPI.DTOs.IdentityCardType;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts
{
    public interface IIdentityCardTypeService
    {
        Task<List<IdentityCardTypeOptionDTO>> GetIdentityCardTypeOptionsAsync(
            CancellationToken cancellationToken = default);
    }
}
