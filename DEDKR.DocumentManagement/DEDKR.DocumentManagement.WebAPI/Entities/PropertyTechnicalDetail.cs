namespace DEDKR.DocumentManagement.WebAPI.Entities
{
    public class PropertyTechnicalDetail
    {
        // Əmlakın texniki məlumatlarının unikal identifikatoru.
        public long Id { get; set; }

        // Əmlak məlumatlarının unikal identifikatoru.
        public long PropertyInformationId { get; set; }

        // Əmlakın ümumi sahəsi (m²).
        public decimal? TotalArea { get; set; }

        // Əmlakın yaşayış sahəsi (m²).
        public decimal? LivingArea { get; set; }

        // Əmlakın əsas sahəsi (m²).
        public decimal? MainArea { get; set; }

        // Əmlakın köməkçi sahəsi (m²).
        public decimal? AuxiliaryArea { get; set; }

        // Əmlakın otaqlarının sayı.
        public int? RoomCount { get; set; }

        // Torpaq sahəsinin ölçüsü (ha).
        public decimal? LandArea { get; set; }

        // Əmlakın tərkibindəki daşınmaz əmlakların sayı.
        public int? PropertyCount { get; set; }
    }
}