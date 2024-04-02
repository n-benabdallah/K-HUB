namespace Hkn.Domain.Modules.Relances.Entities;
public class LienHangfireRelanceEntity
{
    public Guid ModuleId { get; set; }
    public required string HangfireId { get; set; }
    public DateTimeOffset DateExecution { get; set; }
}
