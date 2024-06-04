using Hkn.Application.CoucheCourtiers.Agences.Enums;
using System.Text.Json.Serialization;

namespace Hkn.Application.CoucheCourtiers.Agences.Models;
public class AgenceMomentCle
{
    public Guid Id { get; set; }
    public Guid AgenceId { get; set; }
    public MomentCle Moment { get; set; }
    public DateTimeOffset Date { get; set; }

    // TODO : remettre required et revoir comment gérer le fait de créer un moment clé sans remplir le paramètre Agence?
    [JsonIgnore]
    public Agence? Agence { get; set; }
}
