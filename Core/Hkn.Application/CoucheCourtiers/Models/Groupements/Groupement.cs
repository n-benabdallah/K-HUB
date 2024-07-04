using Hkn.Application.Common.Interfaces;
using Swashbuckle.AspNetCore.Annotations;

namespace Hkn.Application.CoucheCourtiers.Models.Groupements;
public class Groupement : IAuditable, IAuditableUser
{
    public required Guid Id { get; set; }
    public required string Libelle { get; set; }

    //[SwaggerSchema(ReadOnly = true)]
    //public IList<Groupement_Agence>? Agences { get; set; }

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
    public Guid? SuppressionUserId { get; set; }
}
