namespace Hkn.Domain.Common;
internal interface IAuditable
{
    string CreatedBy { get; set; }

    DateTime CreatedAt { get; set; }

    string LastModifiedBy { get; set; }

    DateTime? LastModifiedAt { get; set; }

    string DeletedBy { get; set; }

    DateTime? DeletedAt { get; set; }
}
