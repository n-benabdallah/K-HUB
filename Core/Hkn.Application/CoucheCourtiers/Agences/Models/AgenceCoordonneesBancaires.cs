using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;

namespace Hkn.Application.CoucheCourtiers.Agences.Models;
public class AgenceCoordonneesBancaires : ICoordonneesBancaires, IAuditable, IAuditableUser, IBornable
{
    public Guid Id { get; set; }
    public Guid AgenceId { get; set; }
    public CoordonneesBancairesType? Type { get; set; }
    public string? Titulaire { get; set; }
    public string? Domiciliation { get; set; }
    public string? Iban { get; set; }
    public string? Bic { get; set; }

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