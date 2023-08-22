using AutoMapper;
using Hkn.Module.Notes.Profiles;
using Hkn.Module.Taches.Profiles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Core.UnitTests.Common.Fixtures
{
    public class MapperFixture : IDisposable
    {
        public IMapper Mapper { get; private init; }

        public MapperFixture()
        {
            var configuration = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<NoteProfile>();
                cfg.AddProfile<UserProfile>();
                cfg.AddProfile<ProcedureProfile>();
                cfg.AddProfile<ProjetProfile>();
                cfg.AddProfile<TacheProfile>();
            });
            Mapper = configuration.CreateMapper();
        }

        public void Dispose()
        {

        }
    }
}
