using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Relances.Enums;
using Swashbuckle.AspNetCore.Annotations;

namespace Hkn.Application.Modules.Relances.Models;
public class RelanceFiltre : IAuditableFiltre
{
    public RelanceStatut? Statut { get; set; }
    public RelanceType? Type { get; set; }
    public RelanceFrequence? Frequence { get; set; }
    public RelanceMethode? Methode { get; set; }
    public DateTimeOffset? DebutDate { get; set; }
    public DateTimeOffset? FinDate { get; set; }
    public bool? InclureSupprime { get; set; } = false;
    public DateTimeOffset? CreationDate { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public DateTimeOffset? ModificationDate { get; set; }
    [SwaggerSchema(ReadOnly = true)]
    public Guid? SuppressionToken { get; set; }
}
