using DEDKR.DocumentManagement.WebAPI.Common.Entities.Implementations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DEDKR.DocumentManagement.WebAPI.Database.Configurations
{
    public class BaseEntityConfiguration<TEntity, TKey, TDate>
       : IEntityTypeConfiguration<TEntity>
       where TEntity : BaseEntity<TKey, TDate>
       where TKey : struct
       where TDate : struct
    {
        public virtual void Configure(
            EntityTypeBuilder<TEntity> builder)
        {
            // Primary key configuration
            builder.HasKey(x => x.Uid);

            builder.Property(x => x.Uid)
                .HasColumnName("uid")
                .HasColumnOrder(0);

            // GUID generation configuration
            if (typeof(TKey) == typeof(Guid))
            {
                builder.Property(x => x.Uid)
                    .HasDefaultValueSql("NEWSEQUENTIALID()")
                    .ValueGeneratedOnAdd();
            }

            // Creation audit configuration
            builder.Property(x => x.CreatedBy)
                .HasColumnName("created_by")
                .HasColumnOrder(1)
                .IsRequired(false);

            builder.Property(x => x.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnOrder(2)
                .IsRequired();

            // Update audit configuration
            builder.Property(x => x.UpdatedBy)
                .HasColumnName("updated_by")
                .HasColumnOrder(3)
                .IsRequired(false);

            builder.Property(x => x.UpdatedAt)
                .HasColumnName("updated_at")
                .HasColumnOrder(4)
                .IsRequired(false);

            // Deletion audit configuration
            builder.Property(x => x.DeletedBy)
                .HasColumnName("deleted_by")
                .HasColumnOrder(5)
                .IsRequired(false);

            builder.Property(x => x.DeletedAt)
                .HasColumnName("deleted_at")
                .HasColumnOrder(6)
                .IsRequired(false);

            // Soft delete configuration
            builder.Property(x => x.IsDeleted)
                .HasColumnName("is_deleted")
                .HasColumnOrder(7)
                .HasDefaultValue(false)
                .IsRequired();

            // Global query filter
            builder.HasQueryFilter(x => !x.IsDeleted);
        }
    }
}
