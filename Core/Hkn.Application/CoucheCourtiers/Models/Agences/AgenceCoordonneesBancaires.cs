using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;
using Swashbuckle.AspNetCore.Annotations;
using System.Text.Json.Serialization;

namespace Hkn.Application.CoucheCourtiers.Models.Agences;
public class AgenceCoordonneesBancaires : ICoordonneesBancaires, IAuditable, IBornable
{
    public Guid Id { get; set; }
    public required Guid AgenceId { get; set; }
    public required CoordonneesBancairesType Type { get; set; } = CoordonneesBancairesType.Defaut;
    public required string Titulaire { get; set; }
    public required string Domiciliation { get; set; }
    public required string Iban { get; set; } // FR1420041010050500013M02606
    public required string Bic { get; set; } // CMCIFRPP

    //[JsonIgnore]
    //public Agence? Agence { get; set; }

    // IAuditable
    [SwaggerSchema(ReadOnly = true)]
    public DateTimeOffset CreationDate { get; set; }
    [SwaggerSchema(ReadOnly = true)]
    public DateTimeOffset ModificationDate { get; set; }
    [SwaggerSchema(ReadOnly = true)]
    public DateTimeOffset? SuppressionDate { get; set; }
    [SwaggerSchema(ReadOnly = true)]
    public bool EstSupprime { get; set; } = false;
    [SwaggerSchema(ReadOnly = true)]
    public Guid? SuppressionToken { get; set; } = null;

    // IBornable
    [SwaggerSchema(ReadOnly = true)]
    public required bool EstActif { get; set; }
    [SwaggerSchema(ReadOnly = true)]
    public required DateTimeOffset DebutDate { get; set; }
    [SwaggerSchema(ReadOnly = true)]
    public DateTimeOffset? FinDate { get; set; }
}