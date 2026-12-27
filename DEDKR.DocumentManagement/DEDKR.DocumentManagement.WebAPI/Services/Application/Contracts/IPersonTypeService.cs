using DEDKR.DocumentManagement.WebAPI.DTOs.PersonType;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts
{
    public interface IPersonTypeService
    {
        Task<List<PersonTypeOptionDTO>> GetPersonTypeOptionsAsync(
            CancellationToken cancellationToken = default);
    }
}
