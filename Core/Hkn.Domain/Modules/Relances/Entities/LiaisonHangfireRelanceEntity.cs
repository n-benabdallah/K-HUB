using Hkn.Domain.Modules.Relances.Enums;

namespace Hkn.Domain.Modules.Relances.Entities;
public class LiaisonHangfireRelanceEntity
{
    public Guid ApplicationId { get; set; }
    public Guid HangfireId { get; set; }
    public DateTimeOffset DateExecution { get; set; }
    public LiaisonHangfireRelanceStatutEnum Statut { get; set; }
}
