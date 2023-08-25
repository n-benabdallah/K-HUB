using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Hkn.Infrastructure.Gouv.Models.Sirene;

public class UniteLegale
{
    [JsonPropertyName("siren")]
    public required string Siren { get; set; }

    [JsonPropertyName("statutDiffusionUniteLegale")]
    public required string StatutDiffusionUniteLegale { get; set; }

    [JsonPropertyName("dateCreationUniteLegale")]
    public required DateOnly DateCreationUniteLegale { get; set; }

    [JsonPropertyName("sigleUniteLegale")]
    public string? SigleUniteLegale { get; set; }

    [JsonPropertyName("sexeUniteLegale")]
    public string? SexeUniteLegale { get; set; }

    [JsonPropertyName("prenom1UniteLegale")]
    public string? Prenom1UniteLegale { get; set; }

    [JsonPropertyName("prenom2UniteLegale")]
    public string? Prenom2UniteLegale { get; set; }

    [JsonPropertyName("prenom3UniteLegale")]
    public string? Prenom3UniteLegale { get; set; }

    [JsonPropertyName("prenom4UniteLegale")]
    public string? Prenom4UniteLegale { get; set; }

    [JsonPropertyName("prenomUsuelUniteLegale")]
    public string? PrenomUsuelUniteLegale { get; set; }

    [JsonPropertyName("pseudonymeUniteLegale")]
    public string? PseudonymeUniteLegale { get; set; }

    [JsonPropertyName("identifiantAssociationUniteLegale")]
    public string? IdentifiantAssociationUniteLegale { get; set; }

    [JsonPropertyName("trancheEffectifsUniteLegale")]
    public required string TrancheEffectifsUniteLegale { get; set; }

    [JsonPropertyName("anneeEffectifsUniteLegale")]
    public required string AnneeEffectifsUniteLegale { get; set; }

    [JsonPropertyName("dateDernierTraitementUniteLegale")]
    public DateTimeOffset? DateDernierTraitementUniteLegale { get; set; }

    [JsonPropertyName("nombrePeriodesUniteLegale")]
    public int NombrePeriodesUniteLegale { get; set; }

    [JsonPropertyName("categorieEntreprise")]
    public required string CategorieEntreprise { get; set; }

    [JsonPropertyName("anneeCategorieEntreprise")]
    public required string AnneeCategorieEntreprise { get; set; }

    [JsonPropertyName("periodesUniteLegale")]
    public List<PeriodeUniteLegale>? PeriodesUniteLegale { get; set; }
}
