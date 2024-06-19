using Hkn.Domain.Common.Enums;
using Hkn.Domain.Common.Interfaces;

namespace Hkn.Domain.Application.CoucheCourtiers.Interlocuteurs.Entities;
public class InterlocuteurEmailEntity : IEmailEntity, IAuditableEntity, IAuditableUserEntity
{
    public Guid Id { get; set; }
    public Guid InterlocuteurId { get; set; }

    // IEmaiEntity
    public string? Libelle { get; set; }
    public required string AdresseMail { get; set; }
    public required EmailFonctionEnum Fonction { get; set; } = EmailFonctionEnum.Defaut;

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
}
