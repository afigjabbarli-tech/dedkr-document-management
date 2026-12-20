namespace DEDKR.DocumentManagement.WebAPI.DTOs.Document
{
    public class PropertyTechnicalDetailCreateDTO
    {
        public decimal? total_area { get; set; }
        public decimal? living_area { get; set; }
        public decimal? main_area { get; set; }
        public decimal? auxiliary_area { get; set; }
        public int? room_count { get; set; }
        public decimal? land_area { get; set; }
        public int? floor_number { get; set; }
        public string? entrance { get; set; }
    }
}
