using DEDKR.DocumentManagement.WebAPI.Enums;

namespace DEDKR.DocumentManagement.WebAPI.Entities
{
    public class FileMetadata
    {
        public long Id { get; set; }

        public string OriginalFileName { get; set; } = null!;

        public string StoredFileName { get; set; } = null!;

        public string StorageKey { get; set; } = null!;

        public string ContentType { get; set; } = null!;

        public string Extension { get; set; } = null!;

        public long SizeBytes { get; set; }

        public string? Checksum { get; set; }

        public StorageProvider StorageProvider { get; set; }

        public FileCategory FileCategory { get; set; }

        public FileFormat FileFormat { get; set; }
    }
}
