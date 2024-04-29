namespace Hkn.Application.Common.Interfaces;
public interface IBornable
{
    public bool EstActif { get; set; }
    public DateTimeOffset? DebutDate { get; set; }
    public DateTimeOffset? FinDate { get; set; }
}

