using static Hkn.FunctionalTests.Core.TestSetUp;

namespace Hkn.FunctionalTests.Core;
[TestFixture]
public abstract class BaseTestFixture
{
    [SetUp]
    public async Task TestSetUp()
    {
        await ResetState();
    }
}
