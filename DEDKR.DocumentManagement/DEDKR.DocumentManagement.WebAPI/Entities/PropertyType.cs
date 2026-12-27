namespace DEDKR.DocumentManagement.WebAPI.Entities
{
    public class PropertyType
    {
        // Şəxs növünün unikal identifikatoru.
        public long PersonTypeId { get; set; }

        // Şəxs növünün adı.
        public string Name { get; set; } = null!;

        // Şəxs növü haqqında əlavə məlumat.
        public string? Description { get; set; }
    }
}
