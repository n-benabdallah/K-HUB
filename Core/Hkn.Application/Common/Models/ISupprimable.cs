namespace Hkn.Application.Common.Models;

public interface ISupprimable
{
    public bool EstSupprime { get; set; }

    DateTimeOffset? SuppressionDate { get; set; }
}
