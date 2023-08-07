using Hkn.Application.Common;

namespace Hkn.Persistence.SqlServer.Services;

public class DateTimeService : IDateTime
{
    public DateTime Now => DateTime.UtcNow;
}
