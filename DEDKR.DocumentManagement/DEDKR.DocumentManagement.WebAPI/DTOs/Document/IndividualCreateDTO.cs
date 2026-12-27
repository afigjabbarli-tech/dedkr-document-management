namespace DEDKR.DocumentManagement.WebAPI.DTOs.Document
{
    public class IndividualCreateDTO
    {
        // Fiziki şəxsin adı.
        public string? first_name { get; set; }

        // Fiziki şəxsin soyadı.
        public string? last_name { get; set; }

        // Fiziki şəxsin ata adı.
        public string? patronymic { get; set; }

        // Fiziki şəxsin doğum tarixi.
        public DateTime? birth_date { get; set; }

        // Fiziki şəxsin fərdi identifikasiya nömrəsi (FİN).
        public string? fin { get; set; }

        // Şəxsiyyət vəsiqəsinin növünün identifikatoru (yeni və ya köhnə nəsil).
        public long identity_card_type_id { get; set; }

        // Şəxsiyyət vəsiqəsinin seriyası və nömrəsi.
        public string? identity_card_series_and_number { get; set; }

        // Fiziki şəxsin ünvanı.
        public string? address { get; set; }
    }
}