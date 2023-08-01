using Hkn.Domain.Common;
using Hkn.Domain.Notes;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Domain.Users;

public class UserEntity : BaseEntity
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [EmailAddress]
    [MinLength(5)]
    [MaxLength(320)]
    public required string Email { get; set; }

    [Required]
    [MinLength(2)]
    [MaxLength(255)]
    public required string Prenom { get; set; }

    [Required]
    [MinLength(2)]
    [MaxLength(255)]
    public required string Nom { get; set; }

    public IEnumerable<NoteEntity>? Notes { get; set; }
}
