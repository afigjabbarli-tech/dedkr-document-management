using DEDKR.DocumentManagement.WebAPI.Database.Seedings;
using DEDKR.DocumentManagement.WebAPI.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DEDKR.DocumentManagement.WebAPI.Database.Configurations
{
    public class SourceCategoryConfiguration
        : BaseEntityConfiguration<SourceCategory, Guid, DateTime>
    {
        public override void Configure(
            EntityTypeBuilder<SourceCategory> builder)
        {
            base.Configure(builder);

            // Table
            builder.ToTable("source_categories", table =>
            {
                table.HasCheckConstraint(
                    "ck_source_categories_parent_uid",
                    "[parent_uid] IS NULL OR [parent_uid] <> [uid]");

                table.HasCheckConstraint(
                    "ck_source_categories_display_order",
                    "[display_order] >= 0");
            });

            // Properties
            builder.Property(x => x.ParentUid)
                .HasColumnName("parent_uid")
                .HasColumnOrder(8)
                .IsRequired(false);

            builder.Property(x => x.Name)
                .HasColumnName("name")
                .HasColumnOrder(9)
                .HasMaxLength(255)
                .IsRequired();

            builder.Property(x => x.Description)
                .HasColumnName("description")
                .HasColumnOrder(11)
                .HasMaxLength(2000)
                .IsRequired(false);

            builder.Property(x => x.DisplayOrder)
                .HasColumnName("display_order")
                .HasColumnOrder(12)
                .HasDefaultValue(0)
                .IsRequired();

            // Self-referencing relationship
            builder.HasOne(x => x.Parent)
                .WithMany(x => x.Children)
                .HasForeignKey(x => x.ParentUid)
                .OnDelete(DeleteBehavior.ClientNoAction)
                .HasConstraintName(
                    "fk_source_categories_parent_uid");

            // Indexes
            builder.HasIndex(x => x.ParentUid)
                .HasDatabaseName(
                    "ix_source_categories_parent_uid");

            // Seed data
            SourceCategorySeeder.Seed(builder);
        }
    }
}
