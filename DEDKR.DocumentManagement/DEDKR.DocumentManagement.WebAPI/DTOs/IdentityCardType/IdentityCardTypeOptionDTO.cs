namespace DEDKR.DocumentManagement.WebAPI.DTOs.IdentityCardType
{
    public class IdentityCardTypeOptionDTO
    {
        // Şəxsiyyət vəsiqəsi növünün unikal identifikatoru.
        public long value { get; set; }

        // Şəxsiyyət vəsiqəsi növünün adı.
        public string label { get; set; } = null!;
    }
}
