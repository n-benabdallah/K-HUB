namespace Hkn.Domain.Common;
public interface IAuditableUserEntity
{
    public Guid CreationUserId { get; set; }
    public Guid ModificationUserId { get; set; }
    public Guid SuppressionUserId { get; set; }
}
