namespace Hkn.Domain.Common;

public interface ISupprimableEntity
{
    public bool EstSupprime { get; set; }

    DateTimeOffset? SuppressionDate { get; set; }
}
