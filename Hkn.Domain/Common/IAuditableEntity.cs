namespace Hkn.Domain.Common;
internal interface IAuditableEntity
{
    string CreatedBy { get; set; }

    DateTime CreatedAt { get; set; }

    string LastModifiedBy { get; set; }

    DateTime? LastModifiedAt { get; set; }
}
