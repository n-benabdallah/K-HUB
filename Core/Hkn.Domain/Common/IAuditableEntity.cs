namespace Hkn.Domain.Common;

public interface IAuditableEntity
{
    DateTimeOffset CreationDate { get; set; }

    DateTimeOffset? DerniereModificationDate { get; set; }
}
