namespace DEDKR.DocumentManagement.WebAPI.DTOs.PropertyType
{
    public class PropertyTypeUpdateDTO
    {
        public Guid? parent_uid { get; set; }

        public string name { get; set; } = null!;
        public string? description { get; set; }
        public int display_order { get; set; }
    }
}
