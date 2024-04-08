using Newtonsoft.Json;

namespace Hkn.Application.Modules.Siren.Models;
public class ListeDirigeants
{
    [JsonProperty("results")]
    public List<Dirigeant>? Dirigeants { get; set; }
}
