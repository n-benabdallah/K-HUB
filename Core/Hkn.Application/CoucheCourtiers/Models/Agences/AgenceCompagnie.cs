using System.Text.Json.Serialization;

namespace Hkn.Application.CoucheCourtiers.Models.Agences;
public class AgenceCompagnie
{
    public Guid Id { get; set; }
    public string? Libelle { get; set; }

    [JsonIgnore]
    public List<Agence>? Agences { get; set; }
}
