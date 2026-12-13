namespace DEDKR.DocumentManagement.WebAPI.Exceptions.Application
{
    public class NotFoundException : Exception
    {
        public string EntityName { get; }
        public string PropertyName { get; }
        public object PropertyValue { get; }

        public NotFoundException(
            string entityName,
            string propertyName,
            object propertyValue)
            : base($"Göstərilən meyarlara uyğun məlumat tapılmadı. " +
                   $"[{entityName}.{propertyName} = {propertyValue}]")
        {
            EntityName = entityName;
            PropertyName = propertyName;
            PropertyValue = propertyValue;
        }
    }
}
