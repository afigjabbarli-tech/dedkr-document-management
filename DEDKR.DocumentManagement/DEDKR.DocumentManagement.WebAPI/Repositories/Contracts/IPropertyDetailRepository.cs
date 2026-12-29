using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Contracts
{
    public interface IPropertyDetailRepository
    {
        Task<long> AddPropertyDetailAsync(
            PropertyDetail propertyDetail,
            CancellationToken cancellationToken = default);

        Task<long> AddPropertyInformationAsync(
            PropertyInformation propertyInformation,
            CancellationToken cancellationToken = default);
    }
}
