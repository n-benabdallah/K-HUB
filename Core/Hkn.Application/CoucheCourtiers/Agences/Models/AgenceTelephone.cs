using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;
using System.Text.Json.Serialization;

namespace Hkn.Application.CoucheCourtiers.Agences.Models;
public class AgenceTelephone : ITelephone
{
    public Guid Id { get; set; }
    public Guid AgenceId { get; set; }
    public string? Libelle { get; set; }
    public required string NumeroTelephone { get; set; }
    public TelephoneFonction? Fonction { get; set; }

    [JsonIgnore]
    public Agence? Agence { get; set; }
}

