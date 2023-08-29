using Hkn.Domain.Common;

namespace Hkn.Domain.Modules.Taches.Entities;

public class EquipeEntity : IAuditableEntity, ISupprimableEntity
{
    public Guid Id { get; set; }

    public required string Nom { get; set; }

    public IEnumerable<MembreEntity>? Membres { get; set; }

    public DateTimeOffset CreationDate { get; set; }

    public DateTimeOffset? DerniereModificationDate { get; set; }

    public bool EstSupprime { get; set; }

    public DateTimeOffset? SuppressionDate { get; set; }
}
