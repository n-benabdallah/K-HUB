using Newtonsoft.Json;

namespace Hkn.Application.Modules.Siren.Models;
public class UniteLegale
{
    [JsonProperty("siren")]
    public string? Siren { get; set; }

    //[JsonProperty("nic_siege")]
    //public string NicSiege { get; set; }

    [JsonProperty("nom_complet")]
    public string? Denomination { get; set; }

    [JsonProperty("prenom1UniteLegale")]
    public string? Prenom { get; set; }

    //[JsonProperty("periodesUniteLegale")]
    //public List<PeriodesUniteLegaleDto> PeriodesUniteLegale { get; set; }

    [JsonProperty("date_creation")]
    public DateTime? DateCreation { get; set; }

    [JsonProperty("date_mise_a_jour")]
    public DateTime? DateDernierTraitement { get; set; }

    [JsonProperty("siege", ReferenceLoopHandling = ReferenceLoopHandling.Ignore)]
    public Etablissement? EtablissementSiege { get; set; }
}
