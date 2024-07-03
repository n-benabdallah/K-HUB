using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Enums;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;

namespace Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
public class Interlocuteur : IAuditable, IAuditableUser
{
    public Guid Id { get; set; }
    public required Guid AgenceId { get; set; }
    public required string Nom { get; set; }
    public required string Prenom { get; set; }
    public InterlocuteurCivilite Civilite { get; set; }
    public required InterlocuteurRole Role { get; set; }
    public required InterlocuteurStatut Statut { get; set; }

    // TODO : avoir plutot un seul tel/email par interlocuteur ?
    public IList<InterlocuteurEmail>? Emails { get; set; }
    public IList<InterlocuteurTelephone>? Telephones { get; set; }
    public Agence? Agence { get; set; }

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
