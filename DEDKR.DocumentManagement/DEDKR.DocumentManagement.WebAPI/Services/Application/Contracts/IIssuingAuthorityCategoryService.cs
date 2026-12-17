using DEDKR.DocumentManagement.WebAPI.DTOs.IssuingAuthorityCategory;
using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts
{
    public interface IIssuingAuthorityCategoryService
    {
        Task<List<IssuingAuthorityCategoryOptionDTO>> GetIssuingAuthorityCategoryOptionsAsync(
            CancellationToken cancellationToken = default);
    }
}
