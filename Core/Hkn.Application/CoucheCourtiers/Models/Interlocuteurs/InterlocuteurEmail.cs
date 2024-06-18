using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;

namespace Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
public class InterlocuteurEmail : IEmail, IAuditable, IAuditableUser
{
    public Guid Id { get; set; }
    public Guid InterlocuteurId { get; set; }

    // IEmai
    public string? Libelle { get; set; }
    public required string AdresseMail { get; set; }
    public required EmailFonction Fonction { get; set; } = EmailFonction.Defaut;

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
}