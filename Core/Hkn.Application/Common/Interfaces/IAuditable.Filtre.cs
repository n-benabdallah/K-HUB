namespace Hkn.Application.Common.Interfaces;
public interface IAuditableFiltre
{
    public DateTimeOffset? CreationDate { get; set; }
    public DateTimeOffset? ModificationDate { get; set; }
    public bool? InclureSupprime { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public Guid? SuppressionToken { get; set; }
}
