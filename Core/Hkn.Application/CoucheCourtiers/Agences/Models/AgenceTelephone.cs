using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;

namespace Hkn.Application.CoucheCourtiers.Agences.Models;
public class AgenceTelephone : ITelephone, IAuditable, IAuditableUser
{
    public Guid Id { get; set; }
    public Guid AgenceId { get; set; }
    public string? Libelle { get; set; }
    public int NumeroTelephone { get; set; }
    public TelephoneFonction? Fonction { get; set; }

    // IAuditable
    public DateTimeOffset CreationDate { get; set; } = DateTimeOffset.Now;
    public DateTimeOffset ModificationDate { get; set; }
    public bool EstSupprime { get; set; } = false;
    public DateTimeOffset? SuppressionDate { get; set; }

    // IAuditableUser
    public Guid CreationUserId { get; set; }
    public Guid ModificationUserId { get; set; }
    public Guid SuppressionUserId { get; set; }
}

