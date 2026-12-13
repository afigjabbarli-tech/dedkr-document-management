namespace DEDKR.DocumentManagement.WebAPI.Common.Entities.Contracts
{
    public interface IEntity<TKey>
        where TKey : struct
    {
        public TKey Uid { get; set; }
    }
}
