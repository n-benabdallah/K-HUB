using Hkn.Presentation.DTOs.Modules.Notes;

namespace Hkn.Presentation.DTOs.Temporaries.Users;

public class UserDTO
{
    public Guid Id { get; set; }

    public required string Email { get; set; }

    public required string Prenom { get; set; }

    public required string Nom { get; set; }

    public List<DocumentDTO>? Notes { get; set; }
}
