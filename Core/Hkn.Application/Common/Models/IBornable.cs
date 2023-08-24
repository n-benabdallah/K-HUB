namespace Hkn.Application.Common.Models;

public interface IBornable
{
    DateTimeOffset DebutDate { get; set; }

    DateTimeOffset? FinDate { get; set; }
}
