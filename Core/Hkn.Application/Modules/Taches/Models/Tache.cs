using Hkn.Application.Modules.Notes.Models;
using Hkn.Application.Modules.Taches.Enums;
using Swashbuckle.AspNetCore.Annotations;

namespace Hkn.Application.Modules.Taches.Models;
public class Tache
{
    public Guid Id { get; set; }
    public Guid ModuleId { get; set; }
    public Guid? PersonneAffecteeId { get; set; } = null;
    public required string Titre { get; set; }
    public string? Description { get; set; }
    public TacheStatut Statut { get; set; } = TacheStatut.Brouillon;
    public TacheCriticite Criticite { get; set; } = TacheCriticite.Normal;
    public TacheType Type { get; set; }
    public TacheCategorie Categorie { get; set; }
    [SwaggerSchema(ReadOnly = true)]
    public DateTimeOffset? PublicationDate { get; set; }
    [SwaggerSchema(ReadOnly = true)]
    public DateTimeOffset? AffectationDate { get; set; }
    [SwaggerSchema(ReadOnly = true)]
    public DateTimeOffset? DebutTraitementDate { get; set; }
    [SwaggerSchema(ReadOnly = true)]
    public DateTimeOffset? FinTraitementDate { get; set; }
    // TODO : déplacer dans LiaisonTache
    public List<LiaisonNote>? LiaisonsNotes { get; set; }
}
