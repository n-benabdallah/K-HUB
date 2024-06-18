using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
public class InterlocuteurTelephoneFiltre : IAuditableFiltre, IAuditableUserFiltre
{
    public Guid? InterlocuteurId { get; set; }
    [BindNever]
    public string? Libelle { get; set; }
    public string? NumeroTelephone { get; set; }
    [BindNever]
    public TelephoneFonction? Fonction { get; set; }
    public DateTimeOffset? CreationDate { get; set; }
    [BindNever]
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
}
