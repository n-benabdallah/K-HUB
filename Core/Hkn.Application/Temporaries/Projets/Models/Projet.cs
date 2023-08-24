using Hkn.Application.Common.Models;

namespace Hkn.Application.Temporaries.Projets.Models;

public class Projet : IAuditable, ISupprimable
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
