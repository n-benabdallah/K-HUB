using System.Data.Common;

namespace Hkn.FunctionalTests.Core;
public interface ITestDatabase
{
    Task InitialiseAsync();

    DbConnection GetConnection();

    Task ResetAsync();

    Task DisposeAsync();
}
