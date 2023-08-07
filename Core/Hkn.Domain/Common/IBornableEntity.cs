namespace Hkn.Domain.Common;

public interface IBornableEntity
{
    DateTimeOffset DebutDate { get; set; }

    DateTimeOffset? FinDate { get; set; }
}
