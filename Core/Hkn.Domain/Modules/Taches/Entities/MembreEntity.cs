using Hkn.Domain.Common;
using Hkn.Domain.Modules.Taches.Enums;

namespace Hkn.Domain.Modules.Taches.Entities;

public class MembreEntity : IAuditableEntity, ISupprimableEntity
{
    public Guid Id { get; set; }

    public MembreRoleEnum Role { get; set; }

    public Guid UserId { get; set; }

    public DateTimeOffset CreationDate { get; set; }

    public DateTimeOffset? DerniereModificationDate { get; set; }

    public bool EstSupprime { get; set; }

    public DateTimeOffset? SuppressionDate { get; set; }

    public Guid? EquipeId { get; set; }

    public EquipeEntity? Equipe { get; set; }
}
