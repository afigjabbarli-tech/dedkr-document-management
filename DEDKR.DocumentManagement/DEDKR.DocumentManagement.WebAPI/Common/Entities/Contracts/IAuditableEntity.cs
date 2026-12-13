namespace DEDKR.DocumentManagement.WebAPI.Common.Entities.Contracts
{
    public interface IAuditableEntity<TKey, TDate>
        where TKey : struct
        where TDate : struct
    {
        public TKey? CreatedBy { get; set; }
        public TDate CreatedAt { get; set; }

        public TKey? UpdatedBy { get; set; }
        public TDate? UpdatedAt { get; set; }
    }
}
