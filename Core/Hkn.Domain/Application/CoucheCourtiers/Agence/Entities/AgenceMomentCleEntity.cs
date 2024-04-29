using Hkn.Domain.Application.CoucheCourtiers.Agence.Enums;

namespace Hkn.Domain.Application.CoucheCourtiers.Agence.Entities;
public class AgenceMomentCleEntity
{
    public Guid Id { get; set; }
    public Guid AgenceId { get; set; }
    public MomentCleEnum Moment { get; set; }
    public DateTimeOffset Date { get; set; }
}
