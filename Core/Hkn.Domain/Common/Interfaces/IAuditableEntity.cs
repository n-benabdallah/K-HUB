namespace Hkn.Domain.Common.Interfaces;
public interface IAuditableEntity
{
    public DateTimeOffset CreationDate { get; set; }
    public DateTimeOffset ModificationDate { get; set; }
    public bool EstSupprime { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public Guid? SuppressionToken { get; set; }
}
