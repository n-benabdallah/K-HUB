using Hkn.Application.CoucheCourtiers.Enums;
using System.Text.Json.Serialization;

namespace Hkn.Application.CoucheCourtiers.Models.Agences;
public class AgenceMomentCle
{
    public Guid Id { get; set; }
    public required Guid AgenceId { get; set; }
    public required AgenceEvenement Evenement { get; set; }
    public required DateTimeOffset EvenementDate { get; set; }

    //[JsonIgnore]
    //public Agence? Agence { get; set; }
}
