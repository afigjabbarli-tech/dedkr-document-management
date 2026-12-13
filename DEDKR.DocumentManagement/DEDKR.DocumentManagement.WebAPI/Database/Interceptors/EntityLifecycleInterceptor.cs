using DEDKR.DocumentManagement.WebAPI.Common.Entities.Implementations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace DEDKR.DocumentManagement.WebAPI.Database.Interceptors
{
    public sealed class EntityLifecycleInterceptor : SaveChangesInterceptor
    {
        public override InterceptionResult<int> SavingChanges(
            DbContextEventData eventData,
            InterceptionResult<int> result)
        {
            ProcessEntityLifecycle(eventData.Context);

            return base.SavingChanges(eventData, result);
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            ProcessEntityLifecycle(eventData.Context);

            return base.SavingChangesAsync(
                eventData,
                result,
                cancellationToken);
        }

        private static void ProcessEntityLifecycle(DbContext? context)
        {
            if (context is null)
                return;

            var utcNow = DateTime.UtcNow;

            var entries = context.ChangeTracker
                .Entries<BaseEntity<Guid, DateTime>>()
                .Where(entry =>
                    entry.State == EntityState.Added ||
                    entry.State == EntityState.Modified ||
                    entry.State == EntityState.Deleted)
                .ToList();

            foreach (var entry in entries)
            {
                var entity = entry.Entity;

                switch (entry.State)
                {
                    case EntityState.Added:

                        entity.CreatedAt = utcNow;
                        entity.CreatedBy = null;

                        entity.UpdatedAt = null;
                        entity.UpdatedBy = null;

                        entity.DeletedAt = null;
                        entity.DeletedBy = null;

                        entity.IsDeleted = false;

                        break;

                    case EntityState.Modified:

                        entry.Property(x => x.CreatedAt)
                            .IsModified = false;

                        entry.Property(x => x.CreatedBy)
                            .IsModified = false;

                        entry.Property(x => x.DeletedAt)
                            .IsModified = false;

                        entry.Property(x => x.DeletedBy)
                            .IsModified = false;

                        entry.Property(x => x.IsDeleted)
                            .IsModified = false;

                        entity.UpdatedAt = utcNow;
                        entity.UpdatedBy = null;

                        entry.Property(x => x.UpdatedAt)
                            .IsModified = true;

                        entry.Property(x => x.UpdatedBy)
                            .IsModified = true;

                        break;

                    case EntityState.Deleted:

                        entry.State = EntityState.Unchanged;

                        entity.IsDeleted = true;
                        entity.DeletedAt = utcNow;
                        entity.DeletedBy = null;

                        entry.Property(x => x.IsDeleted)
                            .IsModified = true;

                        entry.Property(x => x.DeletedAt)
                            .IsModified = true;

                        entry.Property(x => x.DeletedBy)
                            .IsModified = true;

                        break;
                }
            }
        }
    }
}
