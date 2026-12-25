namespace DEDKR.DocumentManagement.WebAPI.Options.File
{
    public class FileFormatOptions
    {
        public string Name { get; set; } = null!;

        public List<string> Extensions { get; set; } = [];

        public List<string> ContentTypes { get; set; } = [];
    }
}
