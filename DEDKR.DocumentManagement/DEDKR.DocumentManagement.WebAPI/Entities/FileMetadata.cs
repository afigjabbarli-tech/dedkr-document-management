namespace DEDKR.DocumentManagement.WebAPI.Entities
{
    public class FileMetadata
    {
        public long Id { get; set; }
        public long DocumentId { get; set; }
        public string OriginalFileName { get; set; } = null!;
        public string StoredFileName { get; set; } = null!;
        public string StorageKey { get; set; } = null!;
        public string ContentType { get; set; } = null!;
        public string Extension { get; set; } = null!;
        public long SizeBytes { get; set; }
    }
}
