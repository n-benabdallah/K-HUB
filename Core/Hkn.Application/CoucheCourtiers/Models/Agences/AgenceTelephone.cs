using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;
using Swashbuckle.AspNetCore.Annotations;
using System.Text.Json.Serialization;

namespace Hkn.Application.CoucheCourtiers.Models.Agences;
public class AgenceTelephone : ITelephone, IAuditable
{
    public Guid Id { get; set; }
    public required Guid AgenceId { get; set; }
    public string? Libelle { get; set; }
    public required string NumeroTelephone { get; set; }
    public required TelephoneFonction Fonction { get; set; } = TelephoneFonction.Defaut;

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
}

