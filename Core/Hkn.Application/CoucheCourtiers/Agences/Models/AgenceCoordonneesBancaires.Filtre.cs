using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Hkn.Application.CoucheCourtiers.Agences.Models;
public class AgenceCoordonneesBancairesFiltre : IAuditableFiltre, IAuditableUserFiltre, IBornableFiltre
{
    public Guid? AgenceId { get; set; }
    [BindNever]
    public CoordonneesBancairesType? Type { get; set; }
    [BindNever]
    public string? Titulaire { get; set; }
    [BindNever]
    public string? Domiciliation { get; set; }
    public string? Iban { get; set; }
    [BindNever]
    public string? Bic { get; set; }
    [BindNever]
    public DateTimeOffset? CreationDate { get; set; }
    [BindNever] // [SwaggerSchema(ReadOnly = true)] ne fonctionne pas pour les attributs [FromQuery]
    public DateTimeOffset? ModificationDate { get; set; }
    public bool? InclureSupprime { get; set; } = false;
    [BindNever]
    public DateTimeOffset? SuppressionDate { get; set; }
    [BindNever]
    public Guid? SuppressionToken { get; set; }
    [BindNever]
    public Guid? CreationUserId { get; set; }
    [BindNever]
    public Guid? ModificationUserId { get; set; }
    [BindNever]
    public Guid? SuppressionUserId { get; set; }
    public bool? InclureNonActif { get; set; } = false;
    public DateTimeOffset? DebutDate { get; set; }
    public DateTimeOffset? FinDate { get; set; }
}
