using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;
using Swashbuckle.AspNetCore.Annotations;

namespace Hkn.Application.CoucheCourtiers.Agences.Models;
public class AgenceCoordonneesBancaires : ICoordonneesBancaires, IBornable 
{
    public Guid Id { get; set; }
    public Guid AgenceId { get; set; }
    public CoordonneesBancairesType? Type { get; set; }
    public string? Titulaire { get; set; }
    public string? Domiciliation { get; set; }
    public string? Iban { get; set; }
    public string? Bic { get; set; }

    public Agence? Agence { get; set; }
    // public required Agence Agence { get; set; }

    // IBornable
    [SwaggerSchema(ReadOnly = true)]
    public bool EstActif { get; set; }
    [SwaggerSchema(ReadOnly = true)]
    public DateTimeOffset? DebutDate { get; set; }
    [SwaggerSchema(ReadOnly = true)]
    public DateTimeOffset? FinDate { get; set; }
}