using DEDKR.DocumentManagement.WebAPI.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DEDKR.DocumentManagement.WebAPI.Database.Configurations
{
    public class DocumentTypeConfiguration
        : BaseEntityConfiguration<DocumentType, Guid, DateTime>
    {
        public override void Configure(
            EntityTypeBuilder<DocumentType> builder)
        {
            base.Configure(builder);

            // Table and check constraint configurations
            builder.ToTable("document_types", table =>
            {
                table.HasCheckConstraint(
                    "ck_document_types_parent_uid",
                    "[parent_uid] IS NULL OR [parent_uid] <> [uid]");

                table.HasCheckConstraint(
                    "ck_document_types_display_order",
                    "[display_order] >= 0");
            });

            // Column configurations
            builder.Property(x => x.ParentUid)
                .HasColumnName("parent_uid")
                .HasColumnOrder(8)
                .IsRequired(false);

            builder.Property(x => x.Name)
                .HasColumnName("name")
                .HasColumnOrder(10)
                .HasMaxLength(500)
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

            // Relationship configurations
            builder.HasOne(x => x.Parent)
                .WithMany(x => x.Children)
                .HasForeignKey(x => x.ParentUid)
                .OnDelete(DeleteBehavior.ClientNoAction)
                .HasConstraintName("fk_document_types_parent_uid");

            // Index configurations
            builder.HasIndex(x => x.ParentUid)
                .HasDatabaseName("ix_document_types_parent_uid");
        }
    }
}
