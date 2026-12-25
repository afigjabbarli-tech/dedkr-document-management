namespace DEDKR.DocumentManagement.WebAPI.Options.File
{
    public class FileCategoryOptions
    {
        public Dictionary<string, List<FileFormatOptions>>
            FileCategories
        { get; set; } = [];
    }
}
