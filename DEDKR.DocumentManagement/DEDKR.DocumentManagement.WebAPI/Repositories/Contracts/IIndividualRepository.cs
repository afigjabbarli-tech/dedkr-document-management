using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Contracts
{
    public interface IIndividualRepository
    {
        Task<Individual?> GetIndividualByFinAsync(
            string fin,
            CancellationToken cancellationToken = default);

        Task<long> AddIndividualAsync(
            Individual individual,
            CancellationToken cancellationToken = default);
    }
}
