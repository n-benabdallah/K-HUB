using Hkn.Domain.Common;
using Hkn.Domain.Temporaries.Users;

namespace Hkn.Domain.Abstractions;

public abstract class RelationEntity<TEntity, TRelatedEntity> : ISupprimableEntity
    where TEntity : class
    where TRelatedEntity : class
{
    public required Guid ParentId { get; set; }

    public required TEntity Parent { get; set; }

    public required Guid RelationId { get; set; }

    public required Guid AuteurId { get; set; }

    public UserEntity? Auteur { get; set; }

    public bool EstSupprime { get; set; }

    public DateTimeOffset? SuppressionDate { get; set; }
}
