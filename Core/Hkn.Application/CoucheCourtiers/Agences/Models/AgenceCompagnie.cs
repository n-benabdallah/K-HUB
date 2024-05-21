namespace Hkn.Application.CoucheCourtiers.Agences.Models;
public class AgenceCompagnie 
{
    public Guid Id { get; set; }
    public string? Libelle { get; set; }

    public List<Agence>? Agences { get; set; }
}
