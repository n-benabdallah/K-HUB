namespace Hkn.Domain.Common;
public interface IAuditableEntity
{
    public DateTimeOffset CreationDate { get; set; }
    public DateTimeOffset? ModificationDate { get; set; }
}
