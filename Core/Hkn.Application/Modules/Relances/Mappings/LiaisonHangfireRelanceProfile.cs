using AutoMapper;
using Hkn.Application.Modules.Relances.Models;
using Hkn.Domain.Modules.Relances.Entities;

namespace Hkn.Application.Modules.Relances.Mappings;
public class LiaisonHangfireRelanceProfile : Profile
{
    public LiaisonHangfireRelanceProfile()
    {
        _ = CreateMap<LiaisonHangfireRelanceEntity, LiaisonHangfireRelance>()
            .ReverseMap();
    }
}
