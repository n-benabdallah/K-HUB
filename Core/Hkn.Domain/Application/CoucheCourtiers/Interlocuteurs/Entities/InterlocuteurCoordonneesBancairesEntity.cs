using Hkn.Domain.Common.Enums;
using Hkn.Domain.Common.Interfaces;

namespace Hkn.Domain.Application.CoucheCourtiers.Interlocuteurs.Entities;
public class InterlocuteurCoordonneesBancairesEntity : ICoordonneesBancairesEntity, IAuditableEntity, IAuditableUserEntity, IBornableEntity
{
    public Guid Id { get; set; }
    public Guid InterlocuteurId { get; set; }

    // ICoordonneesBancairesEntity
    public required CoordonneesBancairesTypeEnum Type { get; set; } = CoordonneesBancairesTypeEnum.Defaut;
    public required string Titulaire { get; set; }
    public required string Domiciliation { get; set; }
    public required string Iban { get; set; }
    public required string Bic { get; set; }

    //public required InterlocuteurEntity Interlocuteur { get; set; }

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
