using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
public class InterlocuteurCoordonneesPostalesFiltre : IAuditableFiltre, IAuditableUserFiltre, IBornableFiltre
{
    public Guid? InterlocuteurId { get; set; }
    public CoordonneesPostalesType? Type { get; set; }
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
    public bool? InclureNonActif { get; set; } = false;
    public DateTimeOffset? DebutDate { get; set; }
    public DateTimeOffset? FinDate { get; set; }
}