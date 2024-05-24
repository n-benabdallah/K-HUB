namespace Hkn.Application.Common.Interfaces;
public interface IAuditableUserFiltre
{
    public Guid? CreationUserId { get; set; }
    public Guid? ModificationUserId { get; set; }
    public Guid? SuppressionUserId { get; set; }
}
