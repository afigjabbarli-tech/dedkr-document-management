namespace DEDKR.DocumentManagement.WebAPI.Repositories.Contracts
{
    public interface IDocumentTypePropertyTypeRepository
    {
        Task<bool> IsPropertyTypeAllowedForDocumentTypeAsync(
            long documentTypeId,
            long propertyTypeId,
            CancellationToken cancellationToken = default);
    }
}
