using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Hkn.Infrastructure.Gouv.Models.Sirene;

public class PeriodeUniteLegale
{
    [JsonPropertyName("dateFin")]
    public DateOnly DateFin { get; set; }

    [JsonPropertyName("dateDebut")]
    public DateOnly DateDebut { get; set; }

    [JsonPropertyName("etatAdministratifUniteLegale")]
    public required string EtatAdministratifUniteLegale { get; set; }

    [JsonPropertyName("changementEtatAdministratifUniteLegale")]
    public required bool ChangementEtatAdministratifUniteLegale { get; set; }

    [JsonPropertyName("nomUniteLegale")]
    public string? NomUniteLegale { get; set; }

    [JsonPropertyName("changementNomUniteLegale")]
    public required bool ChangementNomUniteLegale { get; set; }

    [JsonPropertyName("nomUsageUniteLegale")]
    public string? NomUsageUniteLegale { get; set; }

    [JsonPropertyName("changementNomUsageUniteLegale")]
    public required bool ChangementNomUsageUniteLegale { get; set; }

    [JsonPropertyName("denominationUniteLegale")]
    public required string DenominationUniteLegale { get; set; }

    [JsonPropertyName("changementDenominationUniteLegale")]
    public required bool ChangementDenominationUniteLegale { get; set; }

    [JsonPropertyName("denominationUsuelle1UniteLegale")]
    public string? DenominationUsuelle1UniteLegale { get; set; }

    [JsonPropertyName("denominationUsuelle2UniteLegale")]
    public string? DenominationUsuelle2UniteLegale { get; set; }

    [JsonPropertyName("denominationUsuelle3UniteLegale")]
    public string? DenominationUsuelle3UniteLegale { get; set; }

    [JsonPropertyName("changementDenominationUsuelleUniteLegale")]
    public required bool ChangementDenominationUsuelleUniteLegale { get; set; }

    [JsonPropertyName("categorieJuridiqueUniteLegale")]
    public string? CategorieJuridiqueUniteLegale { get; set; }

    [JsonPropertyName("changementCategorieJuridiqueUniteLegale")]
    public required bool ChangementCategorieJuridiqueUniteLegale { get; set; }

    [JsonPropertyName("activitePrincipaleUniteLegale")]
    public string? ActivitePrincipaleUniteLegale { get; set; }

    [JsonPropertyName("nomenclatureActivitePrincipaleUniteLegale")]
    public string? NomenclatureActivitePrincipaleUniteLegale { get; set; }

    [JsonPropertyName("changementActivitePrincipaleUniteLegale")]
    public required bool ChangementActivitePrincipaleUniteLegale { get; set; }

    [JsonPropertyName("nicSiegeUniteLegale")]
    public string? NicSiegeUniteLegale { get; set; }

    [JsonPropertyName("changementNicSiegeUniteLegale")]
    public required bool ChangementNicSiegeUniteLegale { get; set; }

    [JsonPropertyName("economieSocialeSolidaireUniteLegale")]
    public string? EconomieSocialeSolidaireUniteLegale { get; set; }

    [JsonPropertyName("changementEconomieSocialeSolidaireUniteLegale")]
    public required bool ChangementEconomieSocialeSolidaireUniteLegale { get; set; }

    [JsonPropertyName("societeMissionUniteLegale")]
    public string? SocieteMissionUniteLegale { get; set; }

    [JsonPropertyName("changementSocieteMissionUniteLegale")]
    public required bool ChangementSocieteMissionUniteLegale { get; set; }

    [JsonPropertyName("caractereEmployeurUniteLegale")]
    public string? CaractereEmployeurUniteLegale { get; set; }

    [JsonPropertyName("changementCaractereEmployeurUniteLegale")]
    public required bool ChangementCaractereEmployeurUniteLegale { get; set; }
}
