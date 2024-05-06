using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;

namespace Hkn.Application.CoucheCourtiers.Agences.Models;
public class AgenceCoordonneesPostales : ICoordonneesPostales, IAuditable, IAuditableUser, IBornable
{
    public Guid Id { get; set; }
    public Guid AgenceId { get; set; }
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

    // IAuditable
    public DateTimeOffset CreationDate { get; set; } = DateTimeOffset.Now;
    public DateTimeOffset ModificationDate { get; set; }
    public bool EstSupprime { get; set; } = false;
    public DateTimeOffset? SuppressionDate { get; set; }

    // IAuditableUser
    public Guid CreationUserId { get; set; }
    public Guid ModificationUserId { get; set; }
    public Guid SuppressionUserId { get; set; }

    // IBornable
    public bool EstActif { get; set; }
    public DateTimeOffset? DebutDate { get; set; }
    public DateTimeOffset? FinDate { get; set; }
}
