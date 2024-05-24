namespace Hkn.Application.Common.Interfaces;
public interface IBornableFiltre
{
    public bool? InclureNonActif { get; set; }
    public DateTimeOffset? DebutDate { get; set; }
    public DateTimeOffset? FinDate { get; set; }
}
