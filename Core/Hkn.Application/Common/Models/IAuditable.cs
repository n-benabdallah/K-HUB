namespace Hkn.Application.Common.Models;

public interface IAuditable
{
    DateTimeOffset CreationDate { get; set; }

    DateTimeOffset? DerniereModificationDate { get; set; }
}
