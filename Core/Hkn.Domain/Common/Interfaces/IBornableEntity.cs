namespace Hkn.Domain.Common.Interfaces;
public interface IBornableEntity
{
    public bool EstActif { get; set; }
    public DateTimeOffset? DateDebut { get; set; }
    public DateTimeOffset? DateFin { get; set; }
}
