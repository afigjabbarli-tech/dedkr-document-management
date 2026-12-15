using DEDKR.DocumentManagement.WebAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace DEDKR.DocumentManagement.WebAPI.Database.Contexts
{
    public class DocumentManagementDbContext : DbContext
    {
        public DocumentManagementDbContext(
            DbContextOptions<DocumentManagementDbContext> dbContextOptions)
            : base(dbContextOptions) { }

        public DbSet<DocumentType> DocumentTypes
            => Set<DocumentType>();

        public DbSet<StorageInstitution> StorageInstitutions
            => Set<StorageInstitution>();

        public DbSet<DocumentTypeStorageInstitution> DocumentTypeStorageInstitutions
            => Set<DocumentTypeStorageInstitution>();

        public DbSet<Source> Sources 
            => Set<Source>();

        public DbSet<SourceCategory> SourceCategories
            => Set<SourceCategory>();

        public DbSet<PropertyType> PropertyTypes
            => Set<PropertyType>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(DocumentManagementDbContext).Assembly);
        }
    }
}
