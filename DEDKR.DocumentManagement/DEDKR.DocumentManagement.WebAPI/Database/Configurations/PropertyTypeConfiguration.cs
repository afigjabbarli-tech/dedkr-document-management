using DEDKR.DocumentManagement.WebAPI.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DEDKR.DocumentManagement.WebAPI.Database.Configurations
{
    public class PropertyTypeConfiguration
        : BaseEntityConfiguration<PropertyType, Guid, DateTime>
    {
        public override void Configure(EntityTypeBuilder<PropertyType> builder)
        {
            base.Configure(builder);

            // Table configuration
            builder.ToTable("property_types", table =>
            {
                table.HasCheckConstraint(
                    "ck_property_types_parent_uid",
                    "[parent_uid] IS NULL OR [parent_uid] <> [uid]");

                table.HasCheckConstraint(
                    "ck_property_types_display_order",
                    "[display_order] >= 0");
            });

            // Foreign key
            builder.Property(x => x.ParentUid)
                .HasColumnName("parent_uid")
                .HasColumnOrder(8)
                .IsRequired(false);

            // General information
            builder.Property(x => x.Name)
                .HasColumnName("name")
                .HasColumnOrder(9)
                .HasMaxLength(255)
                .IsRequired();

            builder.Property(x => x.Description)
                .HasColumnName("description")
                .HasColumnOrder(10)
                .HasMaxLength(2000)
                .IsRequired(false);

            builder.Property(x => x.DisplayOrder)
                .HasColumnName("display_order")
                .HasColumnOrder(11)
                .HasDefaultValue(0)
                .IsRequired();

            // Relationships (Self-referencing)
            builder.HasOne(x => x.Parent)
                .WithMany(x => x.Children)
                .HasForeignKey(x => x.ParentUid)
                .OnDelete(DeleteBehavior.ClientNoAction)
                .HasConstraintName("fk_property_types_parent_uid");

            // Indexes
            builder.HasIndex(x => x.ParentUid)
                .HasDatabaseName("ix_property_types_parent_uid");

            builder.HasIndex(x => x.Name)
                .HasDatabaseName("ix_property_types_name");
        }
    }
}