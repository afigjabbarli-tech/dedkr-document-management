namespace DEDKR.DocumentManagement.WebAPI.Exceptions.Application
{
    public class NotFoundException : Exception
    {
        public NotFoundException(string message)
            : base(message)
        {
        }
    }
}