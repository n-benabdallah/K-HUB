using Hkn.Application.Common.Models;
using Hkn.Application.Modules.Relances.Enums;

namespace Hkn.Application.Modules.Relances.Models;
public class LienRelance : IAuditable
{
    public Guid Id { get; set; }
    public Guid ModuleId { get; set; }
    public LienRelanceModule Module { get; set; }
    public LienRelanceCoucheMetier CoucheMetier { get; set; }
    public Guid CoucheMetierId { get; set; }
    public Relance? Relance { get; set; }

    // IAuditable
    public DateTimeOffset CreationDate { get; set; }
    public DateTimeOffset ModificationDate { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public bool EstSupprime { get; set; } = false;
}
