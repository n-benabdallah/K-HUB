using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;

namespace Hkn.Domain.Application.CoucheCourtiers.Groupements;
public class GroupementEntity_AgenceEntity
{
    public required Guid GroupementId { get; set; }
    public required Guid AgenceId { get; set; }

    public virtual GroupementEntity? Groupement { get; set; }
    public virtual AgenceEntity? Agence { get; set; }
}
