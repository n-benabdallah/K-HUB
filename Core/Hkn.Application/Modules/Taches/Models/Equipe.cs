using Hkn.Application.Common.Models;
using Hkn.Domain.Modules.Taches.Entities;

namespace Hkn.Application.Modules.Taches.Models;

public class Equipe : IAuditable, ISupprimable
{
    public Guid Id { get; set; }

    public required string Nom { get; set; }

    public IEnumerable<Membre>? Membres { get; set; }

    public DateTimeOffset CreationDate { get; set; }

    public DateTimeOffset? DerniereModificationDate { get; set; }

    public bool EstSupprime { get; set; }

    public DateTimeOffset? SuppressionDate { get; set; }
}
