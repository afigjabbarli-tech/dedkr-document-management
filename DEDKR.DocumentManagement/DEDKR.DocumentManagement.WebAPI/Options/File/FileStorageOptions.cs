namespace DEDKR.DocumentManagement.WebAPI.Options.File
{
    public class FileStorageOptions
    {
        public const string SectionName = "FileStorage";

        public string RootDirectoryName { get; set; } = "uploads";

        public string BaseUrl { get; set; } = null!;

        public int MaxOriginalFileNameLength { get; set; } = 255;

        public bool FlushToDisk { get; set; } = true;
    }
}
