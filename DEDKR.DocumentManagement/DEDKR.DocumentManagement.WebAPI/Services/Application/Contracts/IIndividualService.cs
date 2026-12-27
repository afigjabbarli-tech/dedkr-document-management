using DEDKR.DocumentManagement.WebAPI.DTOs.Individual;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts
{
    public interface IIndividualService
    {
        Task<IndividualDetailDTO> GetIndividualByFinAsync(
            string fin,
            CancellationToken cancellationToken = default);
    }
}
