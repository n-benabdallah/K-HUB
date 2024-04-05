using Newtonsoft.Json;

namespace Hkn.Application.Modules.Siren.Models;
public class ListeUnitesLegales
{
    [JsonProperty("results")]
    public List<UniteLegale>? UnitesLegales { get; set; }
}
