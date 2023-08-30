namespace Hkn.Presentation.DTOs.Modules.Taches;

public class EquipeDTO
{
    public Guid Id { get; set; }

    public required string Nom { get; set; }

    public IEnumerable<MembreDTO>? Membres { get; set; }

    public DateTimeOffset CreationDate { get; set; }

    public DateTimeOffset? DerniereModificationDate { get; set; }

    public bool EstSupprime { get; set; }

    public DateTimeOffset? SuppressionDate { get; set; }
}
