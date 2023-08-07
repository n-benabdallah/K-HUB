namespace Hkn.Domain.Common;

public interface ISoftDeletableEntity
{
    public bool IsDeleted { get; set; }

    Guid? DeletedBy { get; set; }

    DateTimeOffset? DeletedAt { get; set; }
}
