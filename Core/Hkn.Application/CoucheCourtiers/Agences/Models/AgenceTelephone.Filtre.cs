using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Hkn.Application.CoucheCourtiers.Agences.Models;
public class AgenceTelephoneFiltre : IAuditableFiltre, IAuditableUserFiltre
{
    public Guid? AgenceId { get; set; }
    [BindNever]
    public string? Libelle { get; set; }
    public int? NumeroTelephone { get; set; } // TODO : chaine de caracteres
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
