using Hkn.Application.Common.Models;
using Hkn.Application.Modules.Relances.Enums;

namespace Hkn.Application.Modules.Relances.Models;
public class LiaisonHangfireRelance : IAuditable
{
    public Guid ApplicationId { get; set; }
    public Guid HangfireId { get; set; }
    public DateTimeOffset DateExecution { get; set; }
    public LiaisonHangfireRelanceStatut Statut { get; set; }
}
