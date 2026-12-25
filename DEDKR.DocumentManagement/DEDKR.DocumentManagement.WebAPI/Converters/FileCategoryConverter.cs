using DEDKR.DocumentManagement.WebAPI.Enums;

namespace DEDKR.DocumentManagement.WebAPI.Converters
{
    public static class FileCategoryConverter
    {
        public static string ToFolderName(this FileCategory category)
        {
            return category switch
            {
                FileCategory.Unknown => "unknown",
                FileCategory.Image => "images",
                FileCategory.Document => "documents",
                FileCategory.Spreadsheet => "spreadsheets",
                FileCategory.Presentation => "presentations",
                FileCategory.Text => "texts",
                FileCategory.Audio => "audio",
                FileCategory.Video => "videos",
                FileCategory.Archive => "archives",
                FileCategory.Data => "data",

                _ => throw new ArgumentOutOfRangeException(
                    nameof(category),
                    category,
                    "Invalid file category!")
            };
        }
    }
}
