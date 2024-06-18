using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
public class InterlocuteurEmailFiltre : IAuditableFiltre, IAuditableUserFiltre
{
    public Guid? InterlocuteurId { get; set; }
    [BindNever]
    public string? Libelle { get; set; }
    public string? AdresseMail { get; set; }
    [BindNever]
    public EmailFonction? Fonction { get; set; }
    [BindNever]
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
