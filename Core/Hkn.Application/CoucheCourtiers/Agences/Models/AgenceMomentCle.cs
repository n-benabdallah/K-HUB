using Hkn.Application.CoucheCourtiers.Agences.Enums;
using System.Text.Json.Serialization;

namespace Hkn.Application.CoucheCourtiers.Agences.Models;
public class AgenceMomentCle
{
    public Guid Id { get; set; }
    public required Guid AgenceId { get; set; }
    public required AgenceEvenement Evenement { get; set; }
    public required DateTimeOffset EvenementDate { get; set; }

    [JsonIgnore]
    public Agence? Agence { get; set; }
}
