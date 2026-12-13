namespace DEDKR.DocumentManagement.WebAPI.Common.Entities.Contracts
{
    public interface ISoftDeletableEntity<TKey, TDate>
        where TKey : struct
        where TDate : struct
    {
        public TKey? DeletedBy { get; set; }
        public TDate? DeletedAt { get; set; }
        public bool IsDeleted { get; set; }
    }
}
