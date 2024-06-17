using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Interlocuteurs.Enums;
using Hkn.Domain.Application.CoucheCourtiers.Interlocuteurs.Entities;
using Hkn.Domain.Application.CoucheCourtiers.Interlocuteurs.Enums;
using Hkn.Domain.Common.Interfaces;

namespace Hkn.Application.CoucheCourtiers.Interlocuteurs.Models;
public class Interlocuteur : IAuditable, IAuditableUser
{
    public Guid Id { get; set; }
    public required Guid AgenceId { get; set; }
    public required string Nom { get; set; }
    public required string Prenom { get; set; }
    public required InterlocuteurCivilite Civilite { get; set; }
    public required InterlocuteurRole Role { get; set; }
    public required InterlocuteurStatut Statut { get; set; }

    // TODO : avoir plutot un seul tel/email par interlocuteur ?
    public List<InterlocuteurEmail>? Emails { get; set; }
    public List<InterlocuteurCoordonneesPostales>? CoordonneesPostales { get; set; }
    public List<InterlocuteurTelephone>? Telephones { get; set; }

    // IAuditable
    public required DateTimeOffset CreationDate { get; set; }
    public required DateTimeOffset ModificationDate { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public required bool EstSupprime { get; set; } = false;
    public Guid? SuppressionToken { get; set; } = null;

    // IAuditableUser
    public required Guid CreationUserId { get; set; }
    public required Guid ModificationUserId { get; set; }
    public Guid? SuppressionUserId { get; set; }
}
