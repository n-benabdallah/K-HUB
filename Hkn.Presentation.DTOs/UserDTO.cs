namespace Hkn.Presentation.DTOs;

public class UserDTO
{
    public Guid Id { get; set; }

    public required string Email { get; set; }

    public required string Prenom { get; set; }

    public required string Nom { get; set; }

    public List<NoteDTO>? Notes { get; set; }
}
