using Microsoft.Extensions.Logging;
using Moq;

namespace Hkn.UnitTests.Common.Fixtures
{
    public class LoggerFixture<T> : IDisposable where T : class
    {
        public ILogger<T> Logger { get; private init; }

        public LoggerFixture()
        {
            Logger = new Mock<ILogger<T>>().Object;
        }

        public void Dispose()
        {

        }
    }
}
