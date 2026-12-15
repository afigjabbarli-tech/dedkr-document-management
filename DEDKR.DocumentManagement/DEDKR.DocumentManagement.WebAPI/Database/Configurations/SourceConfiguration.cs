using DEDKR.DocumentManagement.WebAPI.Database.Seedings;
using DEDKR.DocumentManagement.WebAPI.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DEDKR.DocumentManagement.WebAPI.Database.Configurations
{
    public class SourceConfiguration
        : BaseEntityConfiguration<Source, Guid, DateTime>
    {
        public override void Configure(EntityTypeBuilder<Source> builder)
        {
            base.Configure(builder);

            // Table configuration
            builder.ToTable("sources", table =>
            {
                table.HasCheckConstraint(
                    "ck_sources_activity_period",
                    "[activity_start_date] IS NULL OR " +
                    "[activity_end_date] IS NULL OR " +
                    "[activity_end_date] >= [activity_start_date]");
            });

            // Foreign key
            builder.Property(x => x.SourceCategoryUid)
                .HasColumnName("source_category_uid")
                .HasColumnOrder(8)
                .IsRequired();

            // General information
            builder.Property(x => x.Name)
                .HasColumnName("name")
                .HasColumnOrder(9)
                .HasMaxLength(500)
                .IsRequired();

            builder.Property(x => x.ShortName)
                .HasColumnName("short_name")
                .HasColumnOrder(10)
                .HasMaxLength(200)
                .IsRequired(false);

            builder.Property(x => x.Abbreviation)
                .HasColumnName("abbreviation")
                .HasColumnOrder(11)
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(x => x.Description)
                .HasColumnName("description")
                .HasColumnOrder(12)
                .HasMaxLength(2000)
                .IsRequired(false);

            // Activity period
            builder.Property(x => x.ActivityStartDate)
                .HasColumnName("activity_start_date")
                .HasColumnOrder(13)
                .HasColumnType("date")
                .IsRequired(false);

            builder.Property(x => x.ActivityEndDate)
                .HasColumnName("activity_end_date")
                .HasColumnOrder(14)
                .HasColumnType("date")
                .IsRequired(false);

            builder.Property(x => x.ActivityPeriodNote)
                .HasColumnName("activity_period_note")
                .HasColumnOrder(15)
                .HasMaxLength(1000)
                .IsRequired(false);

            // Relationships
            builder.HasOne(x => x.SourceCategory)
                .WithMany(x => x.Sources)
                .HasForeignKey(x => x.SourceCategoryUid)
                .OnDelete(DeleteBehavior.ClientNoAction)
                .HasConstraintName("fk_sources_source_category_uid");

            // Indexes
            builder.HasIndex(x => x.SourceCategoryUid)
                .HasDatabaseName("ix_sources_source_category_uid");

            builder.HasIndex(x => x.Name)
                .HasDatabaseName("ix_sources_name");

            builder.HasIndex(x => x.Abbreviation)
                .HasDatabaseName("ix_sources_abbreviation");

            // Seed data
            SourceSeeder.Seed(builder);
        }
    }
}
