namespace Hkn.Application.Common.Interfaces;
public interface IAuditable
{
    public DateTimeOffset CreationDate { get; set; }
    public DateTimeOffset ModificationDate { get; set; }
    public bool EstSupprime { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public Guid? SuppressionToken { get; set; }
}
