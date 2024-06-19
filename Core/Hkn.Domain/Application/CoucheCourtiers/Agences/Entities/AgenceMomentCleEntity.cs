using Hkn.Domain.Application.CoucheCourtiers.Agences.Enums;

namespace Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
public class AgenceMomentCleEntity
{
    public Guid Id { get; set; }
    public Guid AgenceId { get; set; }
    public AgenceEvenementEnum Evenement { get; set; }
    public DateTimeOffset MomentDate { get; set; }

    public virtual required AgenceEntity Agence { get; set; }
}
