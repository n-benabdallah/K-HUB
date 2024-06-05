using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Enums;
using Swashbuckle.AspNetCore.Annotations;

namespace Hkn.Application.CoucheCourtiers.Agences.Models;
public class Agence : IAuditable, IAuditableUser
{
    public Guid Id { get; set; }
    public AgenceType Type { get; set; }
    public string? RaisonSociale { get; set; }
    public string? NomCommercial { get; set; }
    public string? Orias { get; set; }
    public string? Siren { get; set; }
    public AgenceStatut Statut { get; set; }
    public int CapitalSocial { get; set; }
    public string? RCS { get; set; }
    public Guid? CompagnieId { get; set; }

    // TODO : supprimer les listes + liste d'objets à définir
    [SwaggerSchema(ReadOnly = true)]
    public List<Guid>? Groupements_AgencesIds { get; set; }

    [SwaggerSchema(ReadOnly = true)]
    public AgenceCompagnie? Compagnie { get; set; }
    [SwaggerSchema(ReadOnly = true)]
    public List<AgenceEmail>? Emails { get; set; }
    [SwaggerSchema(ReadOnly = true)]
    public List<AgenceCoordonneesPostales>? CoordonneesPostales { get; set; }
    [SwaggerSchema(ReadOnly = true)]
    public List<AgenceCoordonneesBancaires>? CoordonneesBancaires { get; set; }
    [SwaggerSchema(ReadOnly = true)]
    public List<AgenceTelephone>? Telephones { get; set; }
    [SwaggerSchema(ReadOnly = true)]
    public List<AgenceMomentCle>? MomentsCles { get; set; }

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

    // IAuditableUser
    [SwaggerSchema(ReadOnly = true)]
    public Guid CreationUserId { get; set; }
    [SwaggerSchema(ReadOnly = true)]
    public Guid ModificationUserId { get; set; }
    [SwaggerSchema(ReadOnly = true)]
    public Guid SuppressionUserId { get; set; }
}

