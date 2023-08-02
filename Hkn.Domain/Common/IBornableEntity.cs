namespace Hkn.Domain.Common;
internal interface IBornableEntity
{
    DateTime DebutDate { get; set; }

    DateTime? FinDate { get; set; }
}
