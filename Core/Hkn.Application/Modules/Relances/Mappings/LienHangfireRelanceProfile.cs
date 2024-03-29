using AutoMapper;
using Hkn.Application.Modules.Relances.Models;
using Hkn.Domain.Modules.Relances.Entities;

namespace Hkn.Application.Modules.Relances.Mappings;
public class LienHangfireRelanceProfile : Profile
{
    public LienHangfireRelanceProfile()
    {
        _ = CreateMap<LienHangfireRelanceEntity, LienHangfireRelance>()
            .ReverseMap();
    }
}
