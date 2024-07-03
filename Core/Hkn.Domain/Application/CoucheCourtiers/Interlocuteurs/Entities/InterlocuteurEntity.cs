using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Hkn.Domain.Application.CoucheCourtiers.Interlocuteurs.Enums;
using Hkn.Domain.Common.Interfaces;

namespace Hkn.Domain.Application.CoucheCourtiers.Interlocuteurs.Entities;
public class InterlocuteurEntity : IAuditableEntity, IAuditableUserEntity
{
    public Guid Id { get; set; }
    public required Guid AgenceId { get; set; }
    public required string Nom { get; set; }
    public required string Prenom { get; set; }
    public required InterlocuteurCiviliteEnum Civilite { get; set; }
    public required InterlocuteurRoleEnum Role { get; set; }
    public required InterlocuteurStatutEnum Statut { get; set; }

    // TODO : avoir plutot un seul tel/email par interlocuteur ?
    public virtual ICollection<InterlocuteurEmailEntity>? Emails { get; set; }
    public virtual ICollection<InterlocuteurTelephoneEntity>? Telephones { get; set; }
    public virtual required AgenceEntity Agence { get; set; }

    // IAuditableEntity
    public required DateTimeOffset CreationDate { get; set; }
    public required DateTimeOffset ModificationDate { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public required bool EstSupprime { get; set; } = false;
    public Guid? SuppressionToken { get; set; } = null;

    // IAuditableUserEntity
    public required Guid CreationUserId { get; set; }
    public required Guid ModificationUserId { get; set; }
    public Guid? SuppressionUserId { get; set; }
}
