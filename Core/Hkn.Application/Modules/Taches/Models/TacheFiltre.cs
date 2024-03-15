using Hkn.Application.Application.LiaisonsNotes.Models;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Application.Modules.Taches.Enums;

namespace Hkn.Application.Modules.Taches.Models;
public class TacheFiltre
{
    //public Guid? Id { get; set; }
    //public Guid? ExterneId { get; set; }
    public string? Titre { get; set; }
    public TacheStatut? Statut { get; set; }
    public TacheCriticite? Criticite { get; set; }
    public TacheType? Type { get; set; }
    public TacheCategorie? Categorie { get; set; }
    public bool? InclureSupprime { get; set; } = false;
    public DateTimeOffset? SuppressionDate { get; set; }
    public DateTimeOffset? PublicationDate { get; set; }
    public DateTimeOffset? IntervalleDateDebut { get; set; }
    public DateTimeOffset? IntervalleDateFin { get; set; }
    public DateTimeOffset? AffectationDate { get; set; }
    public DateTimeOffset? DebutTraitementDate { get; set; }
    public DateTimeOffset? FinTraitementDate { get; set; }
    public LiaisonNoteFiltre? LiaisonNoteFiltre { get; set; }
}
