namespace Hkn.Application.Common.Interfaces;
public interface IAuditableUser
{
    public Guid CreationUserId { get; set; }
    public Guid ModificationUserId { get; set; }
    public Guid? SuppressionUserId { get; set; }
}
