namespace Hkn.Application.Modules.Taches.Models;

public class Equipe
{
    public Guid Id { get; set; }

    public required string Nom { get; set; }

    public IEnumerable<Membre>? Membres { get; set; }
}
