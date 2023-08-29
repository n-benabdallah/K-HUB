using Hkn.Application.Common.Models;
using Hkn.Application.Modules.Taches.Enums;
using Hkn.Application.Temporaries.Projets.Models;

namespace Hkn.Application.Modules.Taches.Models;

public class Membre : IAuditable, ISupprimable
{
    public Guid Id { get; set; }

    public MembreRole Role { get; set; }

    public Guid UserId { get; set; }

    public DateTimeOffset CreationDate { get; set; }

    public DateTimeOffset? DerniereModificationDate { get; set; }

    public bool EstSupprime { get; set; }

    public DateTimeOffset? SuppressionDate { get; set; }

    public User? User { get; set; }
}
