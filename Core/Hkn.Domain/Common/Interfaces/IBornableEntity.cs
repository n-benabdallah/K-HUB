namespace Hkn.Domain.Common.Interfaces;
public interface IBornableEntity
{
    public bool EstActif { get; set; }
    public DateTimeOffset? DebutDate { get; set; }
    public DateTimeOffset? FinDate { get; set; }
}
