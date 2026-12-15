using DEDKR.DocumentManagement.WebAPI.DTOs.PropertyType;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts
{
    public interface IPropertyTypeService
    {
        Task<Guid> CreatePropertyTypeAsync(
            PropertyTypeCreateDTO propertyTypeCreateDTO,
            CancellationToken cancellationToken);

        Task<PropertyTypeDetailDTO> GetPropertyTypeByUidAsync(
            Guid propertyTypeUid,
            CancellationToken cancellationToken);

        Task<List<PropertyTypeSummaryDTO>> GetAllPropertyTypesAsync(
            CancellationToken cancellationToken);

        Task<List<PropertyTypeOptionDTO>> GetPropertyTypeOptionsAsync(
            CancellationToken cancellationToken);

        Task DeletePropertyTypeAsync(
            Guid propertyTypeUid,
            CancellationToken cancellationToken);

        //Task<PropertyTypeDetailDTO> UpdatePropertyTypeAsync(
        //    Guid propertyTypeUid,
        //    PropertyTypeUpdateDTO propertyTypeUpdateDTO,
        //    CancellationToken cancellationToken);
    }
}
