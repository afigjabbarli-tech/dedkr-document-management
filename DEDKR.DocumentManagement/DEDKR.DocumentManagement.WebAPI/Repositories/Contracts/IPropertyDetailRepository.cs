using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Contracts
{
    public interface IPropertyDetailRepository
    {
        Task<long> AddPropertyDetailAsync(
            PropertyDetail propertyDetail,
            CancellationToken cancellationToken = default);
    }
}
