namespace Hkn.Application.Temporaries.Projets.Models;

public class Projet
{
    public Guid Id { get; set; }

    public required string Nom { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
