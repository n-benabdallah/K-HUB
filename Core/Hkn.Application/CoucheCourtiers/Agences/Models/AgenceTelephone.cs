using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;
using System.Text.Json.Serialization;

namespace Hkn.Application.CoucheCourtiers.Agences.Models;
public class AgenceTelephone : ITelephone
{
    public Guid Id { get; set; }
    public required Guid AgenceId { get; set; }
    public string? Libelle { get; set; }
    public required string NumeroTelephone { get; set; }
    public required TelephoneFonction Fonction { get; set; } = TelephoneFonction.Defaut;

    [JsonIgnore]
    public Agence? Agence { get; set; }
}

