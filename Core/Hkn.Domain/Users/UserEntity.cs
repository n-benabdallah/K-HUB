using Hkn.Domain.Notes;
using Hkn.Domain.Taches;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Domain.Users;

public class UserEntity
{
    public Guid Id { get; set; }

    public required string Email { get; set; }

    public required string Prenom { get; set; }

    public required string Nom { get; set; }

    public IEnumerable<TacheEntity>? Taches { get; set; }

    public IEnumerable<NoteEntity>? Notes { get; set; }
}
