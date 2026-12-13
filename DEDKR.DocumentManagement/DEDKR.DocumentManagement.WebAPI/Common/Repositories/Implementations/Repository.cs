using DEDKR.DocumentManagement.WebAPI.Common.Entities.Implementations;
using DEDKR.DocumentManagement.WebAPI.Common.Repositories.Contracts;
using Microsoft.EntityFrameworkCore;

namespace DEDKR.DocumentManagement.WebAPI.Common.Repositories.Implementations
{
    public abstract class Repository<TEntity, TKey, TDate>
        : IRepository<TEntity, TKey, TDate>
        where TEntity : BaseEntity<TKey, TDate>
        where TKey : struct
        where TDate : struct
    {
        protected readonly DbContext Context;

        protected DbSet<TEntity> Table => Context.Set<TEntity>();

        protected Repository(DbContext dbContext)
        {
            Context = dbContext;
        }

        protected IQueryable<TEntity> Query(bool isTracking)
            => isTracking
            ? Table
            : Table.AsNoTracking();
    }
}
