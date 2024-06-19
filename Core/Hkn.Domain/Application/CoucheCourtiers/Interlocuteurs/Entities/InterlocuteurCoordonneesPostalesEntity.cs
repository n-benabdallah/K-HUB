using Hkn.Domain.Common.Enums;
using Hkn.Domain.Common.Interfaces;

namespace Hkn.Domain.Application.CoucheCourtiers.Interlocuteurs.Entities;
public class InterlocuteurCoordonneesPostalesEntity : ICoordonneesPostalesEntity, IAuditableEntity, IAuditableUserEntity, IBornableEntity
{
    public Guid Id { get; set; }
    public Guid InterlocuteurId { get; set; }

    // ICoordonneesPostalesEntity
    public required CoordonneesPostalesTypeEnum Type { get; set; } = CoordonneesPostalesTypeEnum.Defaut;
    public required int NumeroVoie { get; set; }
    public string? Bis { get; set; }
    public required string TypeVoie { get; set; }
    public required string LibelleVoie { get; set; }
    public string? ComplementAdresse { get; set; }
    public string? CodeCommune { get; set; }
    public required string CodePostal { get; set; }
    public required string LibelleCommune { get; set; }
    public string? Cedex { get; set; }
    public string? CodePaysEtranger { get; set; }
    public string? Adresse { get; set; }
    public string? Latitude { get; set; }
    public string? Longitude { get; set; }

    public virtual required InterlocuteurEntity Interlocuteur { get; set; }

    // IAuditableEntity
    public required DateTimeOffset CreationDate { get; set; }
    public required DateTimeOffset ModificationDate { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public required bool EstSupprime { get; set; } = false;
    public Guid? SuppressionToken { get; set; } = null;

    // IAuditableUserEntity
    public required Guid CreationUserId { get; set; }
    public required Guid ModificationUserId { get; set; }
    public Guid? SuppressionUserId { get; set; }

    // IBornableEntity
    public required bool EstActif { get; set; }
    public required DateTimeOffset DebutDate { get; set; }
    public DateTimeOffset? FinDate { get; set; }
}
