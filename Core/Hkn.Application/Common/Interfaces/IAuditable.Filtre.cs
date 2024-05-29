using Swashbuckle.AspNetCore.Annotations;

namespace Hkn.Application.Common.Interfaces;
public interface IAuditableFiltre
{
    public DateTimeOffset? CreationDate { get; set; }
    [SwaggerSchema(ReadOnly = true)]
    public DateTimeOffset? ModificationDate { get; set; }
    public bool? InclureSupprime { get; set; }
    [SwaggerSchema(ReadOnly = true)]
    public DateTimeOffset? SuppressionDate { get; set; }
    [SwaggerSchema(ReadOnly = true)]
    public Guid? SuppressionToken { get; set; }
}
