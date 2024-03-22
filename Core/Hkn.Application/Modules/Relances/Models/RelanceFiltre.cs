using Hkn.Application.Modules.Relances.Enums;

namespace Hkn.Application.Modules.Relances.Models;
public class RelanceFiltre
{
    public RelanceStatut? Statut { get; set; }
    public RelanceType? Type { get; set; }
    public RelanceFrequence? Frequence { get; set; }
    public RelanceMethode? Methode { get; set; }
    public string? Message { get; set; }
    public Guid? EmetteurId { get; set; }
    public Guid? DestinataireId { get; set; }
    public bool? EstAutomatique { get; set; } = false;
    public DateTimeOffset? DebutDate { get; set; }
    public DateTimeOffset? FinDate { get; set; }
    public bool? InclureSupprime { get; set; } = false;
    public DateTimeOffset? CreationDate { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public DateTimeOffset? ModificationDate { get; set; }
}
