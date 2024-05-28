using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Enums;

namespace Hkn.Application.CoucheCourtiers.Agences.Models;
public class AgenceFiltre : IAuditableFiltre, IAuditableUserFiltre
{
    public Guid? CompagnieId { get; set; }
    public AgenceType? Type { get; set; }
    public string? RaisonSociale { get; set; }
    public string? NomCommercial { get; set; }
    public string? Orias { get; set; }
    public string? Siren { get; set; }
    public AgenceStatut? Statut { get; set; }
    public int? CapitalSocial { get; set; }
    public string? RCS { get; set; }
    public DateTimeOffset? CreationDate { get; set; }
    public DateTimeOffset? ModificationDate { get; set; }
    public bool? InclureSupprime { get; set; } = false;
    public DateTimeOffset? SuppressionDate { get; set; }
    public Guid? SuppressionToken { get; set; }
    public Guid? CreationUserId { get; set; }
    public Guid? ModificationUserId { get; set; }
    public Guid? SuppressionUserId { get; set; }

    public AgenceEmailFiltre? EmailFiltre { get; set; }
    public AgenceTelephoneFiltre? TelephoneFiltre { get; set; }
    public AgenceCoordonneesBancairesFiltre? CoordonneesBancairesFiltre { get; set; }
    public AgenceCoordonneesPostalesFiltre? CoordonneesPostalesFiltre { get; set; }
    public AgenceMomentCleFiltre? MomentCleFiltre { get; set; }
}
