namespace Hkn.Domain.CoucheCourtiers.Agence.Entities;
public class AgenceCompagnieEntity
{
    public Guid Id { get; set; }
    public Guid AgenceId { get; set; }
    public string? Libelle { get; set; }
}
