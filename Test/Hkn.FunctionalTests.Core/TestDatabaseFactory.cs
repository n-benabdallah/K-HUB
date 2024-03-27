namespace Hkn.FunctionalTests.Core;
public static class TestDatabaseFactory
{
    public static async Task<ITestDatabase> CreateAsync()
    {
        TestDatabaseSqlServer database = new TestDatabaseSqlServer();

        await database.InitialiseAsync();

        return database;
    }
}
