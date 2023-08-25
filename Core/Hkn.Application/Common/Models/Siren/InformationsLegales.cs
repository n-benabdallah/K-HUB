using Hkn.Application.Common.Enums.Siren;

namespace Hkn.Application.Common.Models.Sirene;

public class InformationsLegales
{
    public required string Siren { get; set; }

    public required StatutDiffusionLegaleEnum DiffusionLegale { get; set; }
}
