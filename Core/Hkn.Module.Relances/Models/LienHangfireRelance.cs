namespace Hkn.Module.Relances.Models;
public class LienHangfireRelance 
{
    public Guid ModuleId { get; set; }
    public required string HangfireId { get; set; }
    public DateTimeOffset DateExecution { get; set; }
}
