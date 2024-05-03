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
    public Guid? CompagnieId { get; set; }
    public AgenceStatut Statut { get; set; }
    public int CapitalSocial { get; set; }
    public string? RCS { get; set; }
    public List<Guid>? CoordonneesPostalesIds { get; set; }
    public List<Guid>? CoordonneesBancairesIds { get; set; }
    public List<Guid>? EmailsIds { get; set; }
    public List<Guid>? TelephonesIds { get; set; }
    public List<Guid>? MomentsClesIds { get; set; }
    public List<Guid>? Groupements_AgencesIds { get; set; }

    // IAuditable
    public DateTimeOffset CreationDate { get; set; } = DateTimeOffset.Now;
    public DateTimeOffset ModificationDate { get; set; }
    public bool EstSupprime { get; set; } = false;
    public DateTimeOffset? SuppressionDate { get; set; }

    // IAuditableUser
    public Guid CreationUserId { get; set; }
    public Guid ModificationUserId { get; set; }
    public Guid SuppressionUserId { get; set; }
}

