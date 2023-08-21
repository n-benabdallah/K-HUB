using System.ComponentModel.DataAnnotations;

namespace Hkn.Domain.Projet;

public class ProjetEntity
{
    public Guid Id { get; set; }

    public required string Nom { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
