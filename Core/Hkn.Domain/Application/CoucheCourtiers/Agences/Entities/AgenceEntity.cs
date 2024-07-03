using Hkn.Domain.Application.CoucheCourtiers.Agences.Enums;
using Hkn.Domain.Application.CoucheCourtiers.Groupements;
using Hkn.Domain.Application.CoucheCourtiers.Interlocuteurs.Entities;
using Hkn.Domain.Common.Interfaces;

namespace Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
public class AgenceEntity : IAuditableEntity, IAuditableUserEntity
{
    public Guid Id { get; set; }
    public required AgenceTypeEnum Type { get; set; }
    public required string RaisonSociale { get; set; }
    public required string NomCommercial { get; set; }
    public required string Orias { get; set; }
    public required string Siren { get; set; }
    public Guid? CompagnieId { get; set; }
    public required AgenceStatutEnum Statut { get; set; } = AgenceStatutEnum.Inscrit;
    public int? CapitalSocial { get; set; }
    public string? RCS { get; set; }

    public virtual AgenceCompagnieEntity? Compagnie { get; set; }
    public virtual ICollection<AgenceEmailEntity>? Emails { get; set; }
    public virtual ICollection<AgenceCoordonneesPostalesEntity>? CoordonneesPostales { get; set; }
    public virtual ICollection<AgenceCoordonneesBancairesEntity>? CoordonneesBancaires { get; set; }
    public virtual ICollection<AgenceTelephoneEntity>? Telephones { get; set; }
    public virtual ICollection<AgenceMomentCleEntity>? MomentsCles { get; set; }
    public virtual ICollection<InterlocuteurEntity>? Interlocuteurs { get; set; }
    public virtual ICollection<GroupementEntity_AgenceEntity>? Groupements { get; set; }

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
