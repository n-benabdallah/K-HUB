using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Enums;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Hkn.Application.CoucheCourtiers.Agences.Models;
public class AgenceFiltre : IAuditableFiltre, IAuditableUserFiltre
{
    //public Guid? CompagnieId { get; set; } // à remplacer
    public AgenceType? Type { get; set; }
    public string? RaisonSociale { get; set; } // à fusionner pour le filtre
    public string? NomCommercial { get; set; }
    public string? Orias { get; set; }
    public string? Siren { get; set; }
    public AgenceStatut? Statut { get; set; }
    [BindNever]
    public int? CapitalSocial { get; set; }
    [BindNever]
    public string? RCS { get; set; }
    [BindNever]
    public DateTimeOffset? CreationDate { get; set; }
    [BindNever]
    public DateTimeOffset? ModificationDate { get; set; }
    public bool? InclureSupprime { get; set; } = false;
    [BindNever]
    public DateTimeOffset? SuppressionDate { get; set; }
    [BindNever]
    public Guid? SuppressionToken { get; set; }
    [BindNever]
    public Guid? CreationUserId { get; set; }
    [BindNever]
    public Guid? ModificationUserId { get; set; }
    [BindNever]
    public Guid? SuppressionUserId { get; set; }

    public AgenceCompagnieFiltre? CompagnieFiltre { get; set; }
    public AgenceEmailFiltre? EmailFiltre { get; set; }
    public AgenceTelephoneFiltre? TelephoneFiltre { get; set; }
    public AgenceCoordonneesBancairesFiltre? CoordonneesBancairesFiltre { get; set; }
    public AgenceCoordonneesPostalesFiltre? CoordonneesPostalesFiltre { get; set; }
    public AgenceMomentCleFiltre? MomentCleFiltre { get; set; }
}
