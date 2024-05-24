using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;

namespace Hkn.Application.CoucheCourtiers.Agences.Models;
public class AgenceCoordonneesBancairesFiltre : IAuditableFiltre, IAuditableUserFiltre, IBornableFiltre
{
    public Guid? AgenceId { get; set; }
    public CoordonneesBancairesType? Type { get; set; }
    public string? Titulaire { get; set; }
    public string? Domiciliation { get; set; }
    public string? Iban { get; set; }
    public string? Bic { get; set; }
    public DateTimeOffset? CreationDate { get; set; }
    public DateTimeOffset? ModificationDate { get; set; }
    public bool? InclureSupprime { get; set; } = false;
    public DateTimeOffset? SuppressionDate { get; set; }
    public Guid? SuppressionToken { get; set; }
    public Guid? CreationUserId { get; set; }
    public Guid? ModificationUserId { get; set; }
    public Guid? SuppressionUserId { get; set; }
    public bool? InclureNonActif { get; set; } = false;
    public DateTimeOffset? DebutDate { get; set; }
    public DateTimeOffset? FinDate { get; set; }
}
