using Hkn.Application.Modules.Notes.Models;

namespace Hkn.Application.Temporaries.Projets.Models;

public class User
{
    public Guid Id { get; set; }

    public required string Email { get; set; }

    public required string Prenom { get; set; }

    public required string Nom { get; set; }

    public IEnumerable<Note>? Notes { get; set; }
}
