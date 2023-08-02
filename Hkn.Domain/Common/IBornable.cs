namespace Hkn.Domain.Common;
internal interface IBornable
{
    DateTime DebutDate { get; set; }

    DateTime? FinDate { get; set; }
}
