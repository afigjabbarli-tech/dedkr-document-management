using DEDKR.DocumentManagement.WebAPI.DTOs.Document;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts
{
    public interface IPersonService
    {
        Task<long> CreatePersonAsync(PersonDetailCreateDTO personDetailCreateDTO,
            CancellationToken cancellationToken);
    }
}
