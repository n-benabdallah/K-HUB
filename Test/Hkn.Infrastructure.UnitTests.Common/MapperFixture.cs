using AutoMapper;

namespace Hkn.Infrastructure.UnitTests.Common;

public class MapperFixture<TProfile> 
    where TProfile : Profile, new()
{
    public IMapper Mapper { get; private init; }

    public MapperFixture()
    {
        var configuration = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<TProfile>();
        });
        Mapper = configuration.CreateMapper();
    }
}