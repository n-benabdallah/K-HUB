namespace Hkn.Application.Common.Models.Adresses;

public class Adresse
{
    public required int Numero { get; set; }

    public required string Rue { get; set; }

    public required string Ville { get; set; }

    public required int CodeVille { get; set; }

    public required int CodePostal { get; set; }
}
