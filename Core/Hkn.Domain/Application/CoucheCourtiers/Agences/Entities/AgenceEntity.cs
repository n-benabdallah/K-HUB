using Hkn.Domain.Application.CoucheCourtiers.Agences.Enums;
using Hkn.Domain.Common.Interfaces;

namespace Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
public class AgenceEntity : IAuditableEntity, IAuditableUserEntity
{
    public Guid Id { get; set; }
    public AgenceTypeEnum Type { get; set; }
    public string? RaisonSociale { get; set; }
    public string? NomCommercial { get; set; }
    public string? Orias { get; set; }
    public string? Siren { get; set; }
    public Guid? CompagnieId { get; set; }
    public AgenceStatutEnum Statut { get; set; }
    public int? CapitalSocial { get; set; }
    public string? RCS { get; set; }

    // TODO : supprimer les listes
    public List<Guid>? Groupements_AgencesIds { get; set; }

    public AgenceCompagnieEntity? Compagnie { get; set; }
    public List<AgenceEmailEntity>? Emails { get; set; }
    public List<AgenceCoordonneesPostalesEntity>? CoordonneesPostales { get; set; }
    public List<AgenceCoordonneesBancairesEntity>? CoordonneesBancaires { get; set; }
    public List<AgenceTelephoneEntity>? Telephones { get; set; }
    public List<AgenceMomentCleEntity>? MomentsCles { get; set; }

    // IAuditableEntity
    public DateTimeOffset CreationDate { get; set; } = DateTimeOffset.Now;
    public DateTimeOffset ModificationDate { get; set; }
    public bool EstSupprime { get; set; } = false;
    public DateTimeOffset? SuppressionDate { get; set; }
    public Guid? SuppressionToken { get; set; } = null;

    // IAuditableUserEntity
    public Guid CreationUserId { get; set; }
    public Guid ModificationUserId { get; set; }
    public Guid SuppressionUserId { get; set; }
}
