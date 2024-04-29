namespace Hkn.Domain.Common.Interfaces;
public interface ICoordonneesPostalesEntity
{
    public int? NumeroVoie { get; set; }
    public string? Bis { get; set; }
    public string? TypeVoie { get; set; }
    public string? LibelleVoie { get; set; }
    public string? ComplementAdresse { get; set; }
    public string? CodeCommune { get; set; }
    public string? CodePostal { get; set; }
    public string? LibelleCommune { get; set; }
    public string? Cedex { get; set; }
    public string? CodePaysEtranger { get; set; }
    public string? Adresse { get; set; }
    public string? Latitude { get; set; }
    public string? Longitude { get; set; }
}
