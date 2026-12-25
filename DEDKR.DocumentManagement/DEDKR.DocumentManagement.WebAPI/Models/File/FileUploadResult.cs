namespace DEDKR.DocumentManagement.WebAPI.Models.File
{
    public class FileUploadResult
    {
        public string OriginalFileName { get; init; } = null!;

        public string StoredFileName { get; init; } = null!;

        public string StorageKey { get; init; } = null!;

        public string ContentType { get; init; } = null!;

        public string Extension { get; init; } = null!;

        public long SizeBytes { get; init; }

        public string? Checksum { get; init; }
    }
}
