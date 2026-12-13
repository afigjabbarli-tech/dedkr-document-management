namespace DEDKR.DocumentManagement.WebAPI.Entities
{
    //Pivot table...
    public class DocumentTypeStorageInstitution
    {
        public Guid DocumentTypeUid { get; set; }
        public Guid StorageInstitutionUid { get; set; }

        public DocumentType DocumentType { get; set; } = null!;
        public StorageInstitution StorageInstitution { get; set; } = null!;
    }
}
