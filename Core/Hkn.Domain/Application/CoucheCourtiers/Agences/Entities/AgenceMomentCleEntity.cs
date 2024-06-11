using Hkn.Domain.Application.CoucheCourtiers.Agences.Enums;

namespace Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
public class AgenceMomentCleEntity
{
    public Guid Id { get; set; }
    public Guid AgenceId { get; set; }
    public AgenceMomentCleEnum Moment { get; set; }
    // TODO : Remplacer par MomentDate
    public DateTimeOffset Date { get; set; }

    public required AgenceEntity Agence { get; set; }
}
