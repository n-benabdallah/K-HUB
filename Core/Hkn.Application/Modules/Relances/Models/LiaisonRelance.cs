using Hkn.Application.Common.Models;
using Hkn.Application.Modules.Relances.Enums;

namespace Hkn.Application.Modules.Relances.Models;
public class LiaisonRelance : IAuditable
{
    public Guid Id { get; set; }
    public Guid ExterneSystemeId { get; set; }
    public LiaisonRelanceExterneSysteme ExterneSysteme { get; set; }
    public LiaisonRelanceCoucheMetier CoucheMetier { get; set; }
    public Guid CoucheMetierId { get; set; }
    public Relance? Relance { get; set; }

    // IAuditable
    public DateTimeOffset CreationDate { get; set; }
    public DateTimeOffset ModificationDate { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public bool EstSupprime { get; set; } = false;
}
