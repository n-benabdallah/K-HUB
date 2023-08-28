using AutoMapper;
using Hkn.Application.Temporaries.Projets.Profiles;
using Hkn.Application.Temporaries.Users.Profiles;
using Hkn.Module.Notes.Profiles;
using Hkn.Module.Taches.Profiles;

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
