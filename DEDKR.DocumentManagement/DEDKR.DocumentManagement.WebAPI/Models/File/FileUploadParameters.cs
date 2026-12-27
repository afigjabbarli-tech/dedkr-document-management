using DEDKR.DocumentManagement.WebAPI.Constants;
using DEDKR.DocumentManagement.WebAPI.Enums;

namespace DEDKR.DocumentManagement.WebAPI.Models.File
{
    public class FileUploadParameters
    {
        public FileCategory FileCategory { get; set; }

        public FileOwnerType FileOwnerType { get; set; }

        public FilePurpose FilePurpose { get; set; }

        public byte GeneratedFileNameLength { get; set; } =
            FileUploadConstants.DefaultGeneratedFileNameLength;

        public IFormFile File { get; set; } = null!;

        public FileTypeResult ResolvedFileType { get; set; } = null!;
    }
}
