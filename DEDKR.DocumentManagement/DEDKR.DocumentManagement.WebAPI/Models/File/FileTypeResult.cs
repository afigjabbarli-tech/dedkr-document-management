namespace DEDKR.DocumentManagement.WebAPI.Models.File
{
    public class FileTypeResult
    {
        public string Category { get; set; } = null!;

        public string Format { get; set; } = null!;

        public string Extension { get; set; } = null!;

        public string ContentType { get; set; } = null!;
    }
}
