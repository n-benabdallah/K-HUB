using Swashbuckle.AspNetCore.Annotations;

namespace Hkn.Application.Common.Interfaces;
public interface IAuditableUserFiltre
{
    [SwaggerSchema(ReadOnly = true)]
    public Guid? CreationUserId { get; set; }
    [SwaggerSchema(ReadOnly = true)]
    public Guid? ModificationUserId { get; set; }
    [SwaggerSchema(ReadOnly = true)]
    public Guid? SuppressionUserId { get; set; }
}
