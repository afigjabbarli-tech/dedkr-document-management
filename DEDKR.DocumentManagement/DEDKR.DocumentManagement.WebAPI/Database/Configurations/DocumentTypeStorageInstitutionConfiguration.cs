using DEDKR.DocumentManagement.WebAPI.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DEDKR.DocumentManagement.WebAPI.Database.Configurations
{
    public class DocumentTypeStorageInstitutionConfiguration
        : IEntityTypeConfiguration<DocumentTypeStorageInstitution>
    {
        public void Configure(
            EntityTypeBuilder<DocumentTypeStorageInstitution> builder)
        {
            // Table
            builder.ToTable("document_type_storage_institutions");

            // Composite primary key
            builder.HasKey(x => new
            {
                x.DocumentTypeUid,
                x.StorageInstitutionUid
            });

            // Properties
            builder.Property(x => x.DocumentTypeUid)
                .HasColumnName("document_type_uid")
                .HasColumnOrder(0)
                .IsRequired();

            builder.Property(x => x.StorageInstitutionUid)
                .HasColumnName("storage_institution_uid")
                .HasColumnOrder(1)
                .IsRequired();

            // DocumentType relationship
            builder.HasOne(x => x.DocumentType)
                .WithMany(x => x.StorageInstitutions)
                .HasForeignKey(x => x.DocumentTypeUid)
                .OnDelete(DeleteBehavior.ClientNoAction)
                .HasConstraintName(
                    "fk_document_type_storage_institutions_document_type");

            // StorageInstitution relationship
            builder.HasOne(x => x.StorageInstitution)
                .WithMany(x => x.DocumentTypes)
                .HasForeignKey(x => x.StorageInstitutionUid)
                .OnDelete(DeleteBehavior.ClientNoAction)
                .HasConstraintName(
                    "fk_document_type_storage_institutions_storage_institution");

            // Indexes
            builder.HasIndex(x => x.StorageInstitutionUid)
                .HasDatabaseName(
                    "ix_document_type_storage_institutions_storage_institution_uid");
        }
    }
}
