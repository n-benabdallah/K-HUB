using AutoMapper;
using Castle.Core.Logging;
using Hkn.Module.Notes.Profiles;
using Hkn.Module.Notes.Services;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Module.Notes.UnitTests.Fixtures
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
