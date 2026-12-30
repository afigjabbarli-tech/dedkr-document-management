using DEDKR.DocumentManagement.WebAPI.Enums;

namespace DEDKR.DocumentManagement.WebAPI.Entities
{
    public class FileAttachment
    {

        public long Id { get; set; }

        public FileOwnerType FileOwnerType { get; set; }

        public FilePurpose FilePurpose { get; set; }

        public long DocumentId { get; set; }

        public long FileMetadataId { get; set; }

        public bool IsPrimary { get; set; }

        public int SortOrder { get; set; }

    }
}
