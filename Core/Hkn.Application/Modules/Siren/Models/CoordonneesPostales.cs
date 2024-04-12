namespace Hkn.Application.Modules.Siren.Models;
public class CoordonneesPostales
{
    // TODO : tout virer et laisser adresse ? virer adresse car doublon ? laisser les deux ?
    public string? NumeroVoie { get; set; }
    public string? TypeVoie { get; set; }
    public string? LibelleVoie { get; set; }
    public string? ComplementAdresse { get; set; }
    public string? Commune { get; set; }
    public string? CodePostal { get; set; }
    public string? LibelleCommune { get; set; }
    public object? Cedex { get; set; }
    public string? CodePaysEtranger { get; set; }
    public string? Adresse { get; set; }
}
