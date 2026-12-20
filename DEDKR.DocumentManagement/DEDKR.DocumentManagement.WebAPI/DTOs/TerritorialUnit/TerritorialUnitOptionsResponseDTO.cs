namespace DEDKR.DocumentManagement.WebAPI.DTOs.TerritorialUnit
{
    public class TerritorialUnitOptionsResponseDTO
    {
        public TerritorialUnitParentDTO Parent { get; set; } = null!;

        public List<string> Labels { get; set; } = new();

        public List<TerritorialUnitOptionDTO> Options { get; set; } = new();
    }
}
