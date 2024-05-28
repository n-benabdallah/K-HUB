using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Enums;

namespace Hkn.Application.CoucheCourtiers.Agences.Models;
public class Agence : IAuditable, IAuditableUser
{
    public Guid Id { get; set; }
    public AgenceType Type { get; set; }
    public string? RaisonSociale { get; set; }
    public string? NomCommercial { get; set; }
    public string? Orias { get; set; }
    public string? Siren { get; set; }
    public AgenceStatut Statut { get; set; }
    public int CapitalSocial { get; set; }
    public string? RCS { get; set; }
    public Guid? CompagnieId { get; set; }

    // TODO : supprimer les listes + liste d'objets à définir
    public List<Guid>? Groupements_AgencesIds { get; set; }

    public AgenceCompagnie? Compagnie { get; set; }
    public List<AgenceEmail>? Emails { get; set; }
    public List<AgenceCoordonneesPostales>? CoordonneesPostales { get; set; }
    public List<AgenceCoordonneesBancaires>? CoordonneesBancaires { get; set; }
    public List<AgenceTelephone>? Telephones { get; set; }
    public List<AgenceMomentCle>? MomentsCles { get; set; }

    // IAuditable
    public DateTimeOffset CreationDate { get; set; }
    public DateTimeOffset ModificationDate { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public bool EstSupprime { get; set; } = false;
    public Guid? SuppressionToken { get; set; } = null;

    // IAuditableUser
    public Guid CreationUserId { get; set; }
    public Guid ModificationUserId { get; set; }
    public Guid SuppressionUserId { get; set; }
}

