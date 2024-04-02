using AutoMapper;
using Hkn.Domain.Modules.Relances.Entities;
using Hkn.Module.Relances.Models;

namespace Hkn.Module.Relances.Mappings;
public class LienHangfireRelanceProfile : Profile
{
    public LienHangfireRelanceProfile()
    {
        _ = CreateMap<LienHangfireRelanceEntity, LienHangfireRelance>()
            .ReverseMap();
    }
}
