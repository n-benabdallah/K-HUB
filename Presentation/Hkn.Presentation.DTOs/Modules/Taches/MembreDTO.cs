using Hkn.Application.Modules.Taches.Enums;
using Hkn.Presentation.DTOs.Temporaries.Users;

namespace Hkn.Presentation.DTOs.Modules.Taches;

public class MembreDTO
{
    public Guid Id { get; set; }

    public MembreRole Role { get; set; }

    public Guid UserId { get; set; }

    public DateTimeOffset CreationDate { get; set; }

    public DateTimeOffset? DerniereModificationDate { get; set; }

    public bool EstSupprime { get; set; }

    public DateTimeOffset? SuppressionDate { get; set; }

    public UserDTO? User { get; set; }
}
