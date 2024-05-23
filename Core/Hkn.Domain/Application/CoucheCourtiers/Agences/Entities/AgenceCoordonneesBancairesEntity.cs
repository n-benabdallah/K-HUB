using Hkn.Domain.Common.Enums;
using Hkn.Domain.Common.Interfaces;

namespace Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
public class AgenceCoordonneesBancairesEntity : ICoordonneesBancairesEntity, IAuditableEntity, IAuditableUserEntity, IBornableEntity
{
    public Guid Id { get; set; }
    public Guid AgenceId { get; set; }
    public CoordonneesBancairesTypeEnum? Type { get; set; }
    public string? Titulaire { get; set; }
    public string? Domiciliation { get; set; }
    public string? Iban { get; set; }
    public string? Bic { get; set; }

    public required AgenceEntity Agence { get; set; }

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

    // IBornableEntity
    public bool EstActif { get; set; }
    public DateTimeOffset? DebutDate { get; set; }
    public DateTimeOffset? FinDate { get; set; }
}
