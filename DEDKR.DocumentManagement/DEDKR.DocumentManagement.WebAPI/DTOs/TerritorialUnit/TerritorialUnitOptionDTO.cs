namespace DEDKR.DocumentManagement.WebAPI.DTOs.TerritorialUnit
{
    public class TerritorialUnitOptionDTO
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public long TypeId { get; set; }

        public string? TypeName { get; set; }

        public bool HasChildren { get; set; }
    }
}
