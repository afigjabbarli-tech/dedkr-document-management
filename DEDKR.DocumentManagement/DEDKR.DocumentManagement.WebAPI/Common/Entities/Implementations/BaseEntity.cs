using DEDKR.DocumentManagement.WebAPI.Common.Entities.Contracts;

namespace DEDKR.DocumentManagement.WebAPI.Common.Entities.Implementations
{
    public abstract class BaseEntity<TKey, TDate>
        : IEntity<TKey>,
        IAuditableEntity<TKey, TDate>,
        ISoftDeletableEntity<TKey, TDate>
        where TKey : struct
        where TDate : struct
    {
        public TKey Uid { get; set; }

        public TKey? CreatedBy { get; set; }
        public TDate CreatedAt { get; set; }

        public TKey? UpdatedBy { get; set; }
        public TDate? UpdatedAt { get; set; }

        public TKey? DeletedBy { get; set; }
        public TDate? DeletedAt { get; set; }

        public bool IsDeleted { get; set; }
    }
}
