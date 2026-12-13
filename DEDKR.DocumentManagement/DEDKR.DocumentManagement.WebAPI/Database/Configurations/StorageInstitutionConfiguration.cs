using DEDKR.DocumentManagement.WebAPI.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DEDKR.DocumentManagement.WebAPI.Database.Configurations
{
    public sealed class StorageInstitutionConfiguration
        : BaseEntityConfiguration<StorageInstitution, Guid, DateTime>
    {
        public override void Configure(
            EntityTypeBuilder<StorageInstitution> builder)
        {
            base.Configure(builder);

            // Table and constraints
            builder.ToTable("storage_institutions", table =>
            {
                table.HasCheckConstraint(
                    "ck_storage_institutions_activity_period",
                    """
                    [activity_start_date] IS NULL OR
                    [activity_end_date] IS NULL OR
                    [activity_end_date] >= [activity_start_date]
                    """);
            });

            // General information
            builder.Property(x => x.Name)
                .HasColumnName("name")
                .HasColumnOrder(8)
                .HasMaxLength(500)
                .IsRequired();

            builder.Property(x => x.ShortName)
                .HasColumnName("short_name")
                .HasColumnOrder(9)
                .HasMaxLength(200)
                .IsRequired(false);

            builder.Property(x => x.Abbreviation)
                .HasColumnName("abbreviation")
                .HasColumnOrder(10)
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(x => x.Description)
                .HasColumnName("description")
                .HasColumnOrder(11)
                .HasMaxLength(2000)
                .IsRequired(false);

            // Contact information
            builder.Property(x => x.Address)
                .HasColumnName("address")
                .HasColumnOrder(12)
                .HasMaxLength(500)
                .IsRequired(false);

            builder.Property(x => x.PostalCode)
                .HasColumnName("postal_code")
                .HasColumnOrder(13)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsRequired(false);

            builder.Property(x => x.PhoneNumber)
                .HasColumnName("phone_number")
                .HasColumnOrder(14)
                .HasMaxLength(30)
                .IsUnicode(false)
                .IsRequired(false);

            builder.Property(x => x.FaxNumber)
                .HasColumnName("fax_number")
                .HasColumnOrder(15)
                .HasMaxLength(30)
                .IsUnicode(false)
                .IsRequired(false);

            builder.Property(x => x.Email)
                .HasColumnName("email")
                .HasColumnOrder(16)
                .HasMaxLength(254)
                .IsRequired(false);

            builder.Property(x => x.WebsiteUrl)
                .HasColumnName("website_url")
                .HasColumnOrder(17)
                .HasMaxLength(2048)
                .IsRequired(false);

            // Activity information
            builder.Property(x => x.ActivityStartDate)
                .HasColumnName("activity_start_date")
                .HasColumnOrder(18)
                .HasColumnType("date")
                .IsRequired(false);

            builder.Property(x => x.ActivityEndDate)
                .HasColumnName("activity_end_date")
                .HasColumnOrder(19)
                .HasColumnType("date")
                .IsRequired(false);

            builder.Property(x => x.ActivityPeriodNote)
                .HasColumnName("activity_period_note")
                .HasColumnOrder(20)
                .HasMaxLength(1000)
                .IsRequired(false);

            // Indexes
            builder.HasIndex(x => x.Name)
                .HasDatabaseName("ix_storage_institutions_name");

            builder.HasIndex(x => x.Abbreviation)
                .HasDatabaseName("ix_storage_institutions_abbreviation");
        }
    }
}
