namespace DEDKR.DocumentManagement.WebAPI.DTOs.Individual
{
    public class IndividualDetailDTO
    {
        // Şəxsin unikal identifikatoru.
        public long person_id { get; set; }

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

        // Şəxsiyyət vəsiqəsi növünün identifikatoru.
        public long identity_card_type_id { get; set; }

        // Şəxsiyyət vəsiqəsi növünün adı.
        public string? identity_card_type_name { get; set; }

        // Şəxsiyyət vəsiqəsinin seriyası və nömrəsi.
        public string? identity_card_series_and_number { get; set; }

        // Fiziki şəxsin ünvanı.
        public string? address { get; set; }
    }
}
