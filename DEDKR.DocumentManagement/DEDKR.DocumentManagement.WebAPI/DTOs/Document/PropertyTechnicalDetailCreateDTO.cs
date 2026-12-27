namespace DEDKR.DocumentManagement.WebAPI.DTOs.Document
{
    public class PropertyTechnicalDetailCreateDTO
    {
        // Əmlakın ümumi sahəsi (m²).
        public decimal? total_area { get; set; }

        // Əmlakın yaşayış sahəsi (m²).
        public decimal? living_area { get; set; }

        // Əmlakın əsas sahəsi (m²).
        public decimal? main_area { get; set; }

        // Əmlakın köməkçi sahəsi (m²).
        public decimal? auxiliary_area { get; set; }

        // Əmlakın otaqlarının sayı.
        public int? room_count { get; set; }

        // Torpaq sahəsinin ölçüsü (ha).
        public decimal? land_area { get; set; }

        // Əmlakın tərkibindəki daşınmaz əmlakların sayı.
        public int? property_count { get; set; }
    }
}