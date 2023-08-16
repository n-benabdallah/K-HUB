namespace Hkn.Domain.Common;

public interface ISoftDeletableEntity
{
    public bool IsDeleted { get; set; }

    DateTimeOffset? DeletedAt { get; set; }
}
