using Hkn.Domain.Common;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Domain.Projet;

public class ProjetEntity: BaseEntity
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [MinLength(2)]
    [MaxLength(250)]
    public required string Nom { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
