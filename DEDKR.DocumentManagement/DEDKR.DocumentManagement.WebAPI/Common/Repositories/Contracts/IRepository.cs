using DEDKR.DocumentManagement.WebAPI.Common.Entities.Implementations;

namespace DEDKR.DocumentManagement.WebAPI.Common.Repositories.Contracts
{
    public interface IRepository<TEntity, TKey, TDate>
        where TEntity : BaseEntity<TKey, TDate>
        where TKey : struct
        where TDate : struct
    {

    }
}
