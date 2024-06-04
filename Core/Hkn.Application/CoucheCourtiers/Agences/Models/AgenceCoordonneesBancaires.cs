using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;
using Swashbuckle.AspNetCore.Annotations;
using System.Text.Json.Serialization;

namespace Hkn.Application.CoucheCourtiers.Agences.Models;
public class AgenceCoordonneesBancaires : ICoordonneesBancaires, IAuditable, IBornable 
{
    public Guid Id { get; set; }
    public Guid AgenceId { get; set; }
    public CoordonneesBancairesType? Type { get; set; }
    public string? Titulaire { get; set; }
    public string? Domiciliation { get; set; }
    public string? Iban { get; set; }
    public string? Bic { get; set; }

    [JsonIgnore]
    public Agence? Agence { get; set; }

    // IAuditable
    public DateTimeOffset CreationDate { get; set; }
    public DateTimeOffset ModificationDate { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public bool EstSupprime { get; set; } = false;
    public Guid? SuppressionToken { get; set; } = null;

    // IBornable
    [SwaggerSchema(ReadOnly = true)]
    public required bool EstActif { get; set; }
    [SwaggerSchema(ReadOnly = true)]
    public DateTimeOffset? DebutDate { get; set; }
    [SwaggerSchema(ReadOnly = true)]
    public DateTimeOffset? FinDate { get; set; }
}