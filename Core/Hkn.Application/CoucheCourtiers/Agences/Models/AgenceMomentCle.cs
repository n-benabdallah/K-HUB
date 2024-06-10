using Hkn.Application.CoucheCourtiers.Agences.Enums;
using System.Text.Json.Serialization;

namespace Hkn.Application.CoucheCourtiers.Agences.Models;
public class AgenceMomentCle
{
    public Guid Id { get; set; }
    public Guid AgenceId { get; set; }
    public MomentCle Moment { get; set; }
    public DateTimeOffset Date { get; set; }

    [JsonIgnore]
    public Agence? Agence { get; set; }
}
