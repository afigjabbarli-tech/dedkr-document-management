using DEDKR.DocumentManagement.WebAPI.Enums;

namespace DEDKR.DocumentManagement.WebAPI.Converters
{
    public static class FileOwnerTypeConverter
    {
        public static string ToFolderName(this FileOwnerType ownerType)
        {
            return ownerType switch
            {
                FileOwnerType.Unknown => "unknown",
                FileOwnerType.Document => "documents",

                _ => throw new ArgumentOutOfRangeException(
                    nameof(ownerType),
                    ownerType,
                    "Invalid file owner type!")
            };
        }
    }
}
