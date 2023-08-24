using AutoMapper;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Domain.Modules.Taches.Entities;

namespace Hkn.Module.Taches.Profiles;

public class ProcedureProfile : Profile
{
    public ProcedureProfile()
    {
        _ = CreateMap<ProcedureEntity, Procedure>()
        .ReverseMap();
    }
}
