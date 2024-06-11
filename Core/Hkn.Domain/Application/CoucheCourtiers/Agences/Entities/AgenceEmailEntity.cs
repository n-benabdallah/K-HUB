using Hkn.Domain.Common.Enums;
using Hkn.Domain.Common.Interfaces;

namespace Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
public class AgenceEmailEntity : IEmailEntity, IAuditableEntity, IAuditableUserEntity
{
    public Guid Id { get; set; }
    public Guid AgenceId { get; set; }

    // IEmaiEntity
    public string? Libelle { get; set; }
    public required string AdresseMail { get; set; }
    public required EmailFonctionEnum Fonction { get; set; } = EmailFonctionEnum.Defaut;

    // TODO : required ?
    public AgenceEntity? Agence { get; set; }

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
}
