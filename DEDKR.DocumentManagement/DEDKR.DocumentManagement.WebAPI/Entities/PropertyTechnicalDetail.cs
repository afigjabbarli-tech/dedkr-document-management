namespace DEDKR.DocumentManagement.WebAPI.Entities
{
    public class PropertyTechnicalDetail
    {
        public long Id { get; set; }
        public long PropertyDetailId { get; set; }

        public decimal? TotalArea { get; set; }
        public decimal? LivingArea { get; set; }
        public decimal? MainArea { get; set; }
        public decimal? AuxiliaryArea { get; set; }
        public int? RoomCount { get; set; }
        public decimal? LandArea { get; set; }
        public int? FloorNumber { get; set; }
        public string? Entrance { get; set; }
    }
}
