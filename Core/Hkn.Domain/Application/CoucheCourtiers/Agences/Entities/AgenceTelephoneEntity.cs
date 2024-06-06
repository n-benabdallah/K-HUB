using Hkn.Domain.Common.Enums;
using Hkn.Domain.Common.Interfaces;

namespace Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
public class AgenceTelephoneEntity : ITelephoneEntity, IAuditableEntity, IAuditableUserEntity
{
    public Guid Id { get; set; }
    public Guid AgenceId { get; set; }
    public string? Libelle { get; set; }
    public required string NumeroTelephone { get; set; }
    public TelephoneFonctionEnum? Fonction { get; set; }

    public AgenceEntity? Agence { get; set; }

    // IAuditableEntity
    public DateTimeOffset CreationDate { get; set; } = DateTimeOffset.Now;
    public DateTimeOffset ModificationDate { get; set; }
    public bool EstSupprime { get; set; } = false;
    public DateTimeOffset? SuppressionDate { get; set; }
    public Guid? SuppressionToken { get; set; } = null;

    // IAuditableUserEntity
    public Guid CreationUserId { get; set; }
    public Guid ModificationUserId { get; set; }
    public Guid SuppressionUserId { get; set; }
}
