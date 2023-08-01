namespace Hkn.Presentation.DTOs;

public class ProjetDTO
{
    public Guid Id { get; set; }

    public required string Nom { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
