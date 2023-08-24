namespace Hkn.Presentation.DTOs.Temporaries.Projets;

public class ProjetDTO
{
    public Guid Id { get; set; }

    public required string Nom { get; set; }

    // IAuditableEntity
    public DateTimeOffset CreationDate { get; set; } = DateTimeOffset.Now;
    public DateTimeOffset? DerniereModificationDate { get; set; }
}
