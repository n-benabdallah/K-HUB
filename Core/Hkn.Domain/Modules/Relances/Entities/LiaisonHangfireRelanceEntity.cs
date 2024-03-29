using Hkn.Domain.Modules.Relances.Enums;

namespace Hkn.Domain.Modules.Relances.Entities;
public class LiaisonHangfireRelanceEntity
{
    public Guid ModuleId { get; set; }
    public required string HangfireId { get; set; }
    public DateTimeOffset DateExecution { get; set; }
}
