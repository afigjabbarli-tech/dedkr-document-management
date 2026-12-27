namespace DEDKR.DocumentManagement.WebAPI.Entities
{
    public class IdentityCardType
    {
        // Şəxsiyyət vəsiqəsi növünün unikal identifikatoru.
        public long IdentityCardTypeId { get; set; }

        // Şəxsiyyət vəsiqəsi növünün adı.
        public string Name { get; set; } = null!;

        // Şəxsiyyət vəsiqəsinin növü haqqında əlavə məlumat.
        public string? Description { get; set; }
    }
}
