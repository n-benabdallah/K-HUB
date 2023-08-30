using Hkn.Application.Common.Models;
using Hkn.Application.Modules.Taches.Enums;
using Hkn.Application.Temporaries.Projets.Models;

namespace Hkn.Application.Modules.Taches.Models;

public class Tache : IAuditable, ISupprimable
{
    public Guid Id { get; set; }

    public required Guid Related { get; set; }

    public required TacheStatut Statut { get; set; } = TacheStatut.Brouillon;

    public required TacheCriticite Criticite { get; set; } = TacheCriticite.Information;

    public required TacheVisibilite Visibilite { get; set; }

    public required TacheType Type { get; set; }

    public required string RelatedType { get; set; }

    public required string Titre { get; set; }

    public required string Description { get; set; }

    public Guid? AffectationMembreId { get; set; }

    public Membre? AffectationMembre { get; set; }

    /**
     * IAuditable
     */
    public DateTimeOffset CreationDate { get; set; } = DateTimeOffset.Now;
    public DateTimeOffset? DerniereModificationDate { get; set; }

    /**
     * ISupprimable
     */
    public bool EstSupprime { get; set; } = false;
    public DateTimeOffset? SuppressionDate { get; set; }
}
