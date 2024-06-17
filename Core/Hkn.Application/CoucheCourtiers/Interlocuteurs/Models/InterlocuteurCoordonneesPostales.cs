using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;

namespace Hkn.Application.CoucheCourtiers.Interlocuteurs.Models;
public class InterlocuteurCoordonneesPostales : ICoordonneesPostales, IAuditable, IAuditableUser, IBornable
{
    public Guid Id { get; set; }
    public Guid InterlocuteurId { get; set; }

    // ICoordonneesPostales
    public required CoordonneesPostalesType Type { get; set; } = CoordonneesPostalesType.Defaut;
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

    public required Interlocuteur Interlocuteur { get; set; }

    // IAuditable
    public required DateTimeOffset CreationDate { get; set; }
    public required DateTimeOffset ModificationDate { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public required bool EstSupprime { get; set; } = false;
    public Guid? SuppressionToken { get; set; } = null;

    // IAuditableUser
    public required Guid CreationUserId { get; set; }
    public required Guid ModificationUserId { get; set; }
    public Guid? SuppressionUserId { get; set; }

    // IBornable
    public required bool EstActif { get; set; }
    public required DateTimeOffset DebutDate { get; set; }
    public DateTimeOffset? FinDate { get; set; }
}
