namespace Hkn.Application.Common.Models.RisquesGeographiques;

public class RisqueSismique
{
    public required string CodeInsee { get; set; }
    public required string LibelleCommune { get; set; }
    public required string CodeZone { get; set; }
    public required string ZoneSismisite { get; set; }
}
