using DEDKR.DocumentManagement.WebAPI.Enums;

namespace DEDKR.DocumentManagement.WebAPI.Converters
{
    public static class FilePurposeConverter
    {
        public static string ToFolderName(this FilePurpose purpose)
        {
            return purpose switch
            {
                FilePurpose.Unknown => "unknown",
                FilePurpose.PrimaryPropertyDocument => "primary-property-documents",
                FilePurpose.PropertyDocumentAttachment => "property-document-attachments",

                _ => throw new ArgumentOutOfRangeException(
                    nameof(purpose),
                    purpose,
                    "Invalid file purpose!")
            };
        }
    }
}
