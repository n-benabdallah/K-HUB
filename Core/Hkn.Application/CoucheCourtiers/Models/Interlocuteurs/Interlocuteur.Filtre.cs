using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Enums;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
public class InterlocuteurFiltre : IAuditableFiltre, IAuditableUserFiltre
{
    public Guid? Id { get; set; }
    public Guid? AgenceId { get; set; }
    public string? Nom { get; set; }
    public string? Prenom { get; set; }
    public InterlocuteurCivilite? Civilite { get; set; }
    public InterlocuteurRole? Role { get; set; }
    public InterlocuteurStatut? Statut { get; set; }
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
    public InterlocuteurEmailFiltre? EmailFiltre { get; set; }
    public InterlocuteurTelephoneFiltre? TelephoneFiltre { get; set; }
    public InterlocuteurCoordonneesPostalesFiltre? CoordonneesPostalesFiltre { get; set; }
}
