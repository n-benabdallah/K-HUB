namespace Hkn.Application.Common.Models.RisquesGeographiques;

public class RisqueInondation
{
    public required string CodeNationalAzi { get; set; }
    public required string LibelleAzi { get; set; }
    public required string LibelleCommune { get; set; }
    public required string CodeInsee { get; set; }
    public List<LibelleRisque>? ListeLibelleRisque { get; set; }
    public DateOnly DateDebutProgrammation { get; set; }
    public DateOnly DateFinProgrammation { get; set; }
    public DateOnly DateDebutEtude { get; set; }
    public DateOnly DateFinEtude { get; set; }
    public DateOnly DateDebutInformation { get; set; }
    public DateOnly DateFinInformation { get; set; }
    public DateOnly DateRealisation { get; set; }
    public DateOnly DateDiffusion { get; set; }
    public DateOnly DatePublicationWeb { get; set; }
}


