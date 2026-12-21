using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Contracts
{
    public interface IPropertyTechnicalDetailRepository
    {
        Task AddPropertyTechnicalDetailAsync(
            PropertyTechnicalDetail propertyTechnicalDetail,
            CancellationToken cancellationToken = default);
    }
}
