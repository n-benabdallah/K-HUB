using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Application.Modules.Taches.Enums;

namespace Hkn.Application.Modules.Taches.Models;
public class TacheFiltre
{
    public string? Titre { get; set; }
    public TacheStatut? Statut { get; set; }
    public TacheCriticite? Criticite { get; set; }
    public TacheType? Type { get; set; }
    public TacheCategorie? Categorie { get; set; }
    public Guid? PersonneAffecteeId { get; set; }
    public bool? InclureSupprime { get; set; } = false;
    public DateTimeOffset? SuppressionDate { get; set; }
    public DateTimeOffset? PublicationDate { get; set; }
    public DateTimeOffset? IntervalleDateDebut { get; set; }
    public DateTimeOffset? IntervalleDateFin { get; set; }
    public DateTimeOffset? AffectationDate { get; set; }
    public DateTimeOffset? DebutTraitementDate { get; set; }
    public DateTimeOffset? FinTraitementDate { get; set; }
    public LienNoteFiltre? LienNoteFiltre { get; set; }
 }
