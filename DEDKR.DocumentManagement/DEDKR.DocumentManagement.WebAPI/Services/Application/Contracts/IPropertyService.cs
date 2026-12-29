using DEDKR.DocumentManagement.WebAPI.DTOs.Document;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts
{
    public interface IPropertyService
    {
        Task<long> CreatePropertyAsync(
            long documentId,
            long documentTypeId,
            PropertyDetailCreateDTO propertyDetailCreateDTO,
            CancellationToken cancellationToken = default);
    }
}
