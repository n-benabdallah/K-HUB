using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;

namespace Hkn.Application.CoucheCourtiers.Agences.Models;
public class AgenceTelephone : ITelephone
{
    public Guid Id { get; set; }
    public Guid AgenceId { get; set; }
    public string? Libelle { get; set; }
    public int NumeroTelephone { get; set; }
    public TelephoneFonction? Fonction { get; set; }

    public required Agence Agence { get; set; }
}

