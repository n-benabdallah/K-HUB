using Hkn.Application.Common.Enums;

namespace Hkn.Application.Common.Interfaces;
public interface ITelephoneEntity
{
    public string? Libelle { get; set; }
    public int NumeroTelephone { get; set; }
    public TelephoneFonction? Fonction { get; set; }
}

