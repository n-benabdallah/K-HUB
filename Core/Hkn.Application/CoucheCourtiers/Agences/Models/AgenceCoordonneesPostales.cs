using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;
using Swashbuckle.AspNetCore.Annotations;
using System.Text.Json.Serialization;

namespace Hkn.Application.CoucheCourtiers.Agences.Models;
public class AgenceCoordonneesPostales : ICoordonneesPostales, IBornable
{
    public Guid Id { get; set; }
    public required Guid AgenceId { get; set; }
    public CoordonneesPostalesType? Type { get; set; } = CoordonneesPostalesType.Defaut;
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

    [JsonIgnore]
    public Agence? Agence { get; set; }

    // IBornable
    [SwaggerSchema(ReadOnly = true)]
    public required bool EstActif { get; set; }
    [SwaggerSchema(ReadOnly = true)]
    public required DateTimeOffset DebutDate { get; set; }
    [SwaggerSchema(ReadOnly = true)]
    public DateTimeOffset? FinDate { get; set; }
}
