namespace Hkn.Domain.Common;
internal interface ISoftDeletableEntity
{
    string DeletedBy { get; set; }

    DateTime? DeletedAt { get; set; }
}
