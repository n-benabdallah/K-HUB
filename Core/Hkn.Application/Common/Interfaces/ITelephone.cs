using Hkn.Application.Common.Enums;

namespace Hkn.Application.Common.Interfaces;
public interface ITelephone
{
    public string? Libelle { get; set; }
    public string NumeroTelephone { get; set; }
    public TelephoneFonction? Fonction { get; set; }
}

