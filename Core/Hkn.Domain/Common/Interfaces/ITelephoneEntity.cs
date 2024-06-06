using Hkn.Domain.Common.Enums;

namespace Hkn.Domain.Common.Interfaces;
public interface ITelephoneEntity
{
    public string? Libelle { get; set; }
    public string NumeroTelephone { get; set; }
    public TelephoneFonctionEnum? Fonction { get; set; }
}
