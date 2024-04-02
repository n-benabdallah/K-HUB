using Hkn.Application.Modules.Relances.Enums;

namespace Hkn.Application.Modules.Relances.Models;
public class Relance
{
    public Guid Id { get; set; }
    public Guid ModuleId { get; set; }
    public RelanceStatut Statut { get; set; } = RelanceStatut.Cree;
    public RelanceType Type { get; set; }
    public RelanceFrequence Frequence { get; set; }
    public RelanceMethode Methode { get; set; }
    // TOOD : json Data
    public string? Message { get; set; }
    public Guid EmetteurId { get; set; }
    public Guid DestinataireId { get; set; }
    // Fin
    // TOOD : supprimer
    public bool EstAutomatique { get; set; } = false;
    // TOOD : non null
    public DateTimeOffset? DebutDate { get; set; }
    public DateTimeOffset FinDate { get; set; }
}
