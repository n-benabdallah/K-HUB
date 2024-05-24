using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Enums;

namespace Hkn.Application.CoucheCourtiers.Agences.Models;
public class AgenceFiltre : IAuditableFiltre, IAuditableUserFiltre
{
    public AgenceType? Type { get; set; }
    public string? RaisonSociale { get; set; }
    public string? NomCommercial { get; set; }
    public string? Orias { get; set; }
    public string? Siren { get; set; }
    public string? Compagnie { get; set; }
    public AgenceStatut? Statut { get; set; }
    public int? CapitalSocial { get; set; }
    public string? RCS { get; set; }
    public string? Adresse { get; set; }
    public string? Email { get; set; }
    public int? Telephone { get; set; }
    public string? Groupement { get; set; }
    public DateTimeOffset? CreationDate { get; set; }
    public DateTimeOffset? ModificationDate { get; set; }
    public bool? InclureSupprime { get; set; } = false;
    public DateTimeOffset? SuppressionDate { get; set; }
    public Guid? SuppressionToken { get; set; }
    public Guid? CreationUserId { get; set; }
    public Guid? ModificationUserId { get; set; }
    public Guid? SuppressionUserId { get; set; }
}
