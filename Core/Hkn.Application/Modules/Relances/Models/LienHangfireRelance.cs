using Hkn.Application.Common.Models;
using Hkn.Application.Modules.Relances.Enums;

namespace Hkn.Application.Modules.Relances.Models;
public class LienHangfireRelance 
{
    public Guid ModuleId { get; set; }
    public required string HangfireId { get; set; }
    public DateTimeOffset DateExecution { get; set; }
}
