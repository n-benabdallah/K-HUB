using Hkn.Domain.Common;
using Hkn.Domain.Modules.Relances.Enums;

namespace Hkn.Domain.Modules.Relances.Entities;
public class RelanceEntity : IAuditableEntity
{
    public Guid Id { get; set; }
    public Guid ApplicationId { get; set; }
    public RelanceStatutEnum Statut { get; set; } = RelanceStatutEnum.Cree;
    public RelanceTypeEnum Type { get; set; } 
    public RelanceFrequenceEnum Frequence { get; set; }
    public RelanceMethodeEnum Methode { get; set; }
    public string? Message { get; set; }
    public Guid EmetteurId { get; set; }
    public Guid DestinataireId { get; set; }
    public bool EstAutomatique { get; set; } = false;
    public DateTimeOffset? DebutDate { get; set; }
    public DateTimeOffset FinDate { get; set; }

    // IAuditableEntity
    public DateTimeOffset CreationDate { get; set; } = DateTimeOffset.Now;
    public DateTimeOffset ModificationDate { get; set; }
    public bool EstSupprime { get; set; } = false;
    public DateTimeOffset? SuppressionDate { get; set; }
}
