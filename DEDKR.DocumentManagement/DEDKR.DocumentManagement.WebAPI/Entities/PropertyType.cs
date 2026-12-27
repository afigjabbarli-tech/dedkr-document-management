namespace DEDKR.DocumentManagement.WebAPI.Entities
{
    public class PropertyType
    {
        public long Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }
    }
}
