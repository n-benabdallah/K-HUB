using Hkn.Domain.Common;

namespace Hkn.Domain.Temporaries.Projets;

public class ProjetEntity : IAuditableEntity, ISupprimableEntity
{
    public Guid Id { get; set; }

    public required string Nom { get; set; }

    // IAuditableEntity
    public DateTimeOffset CreationDate { get; set; } = DateTimeOffset.Now;
    public DateTimeOffset? DerniereModificationDate { get; set; }

    // ISupprimableEntity
    public bool EstSupprime { get; set; } = false;
    public DateTimeOffset? SuppressionDate { get; set; }
}
