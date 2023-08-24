using AutoMapper;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Presentation.DTOs.Modules.Taches;

namespace Hkn.Presentation.DTOs.Profiles;

public class ProcedureProfile : Profile
{
    public ProcedureProfile()
    {
        CreateMap<ProcedureDTO, Procedure>()
            .ForMember(m => m.CreationDate, dto => dto.Ignore())
            .ReverseMap();
    }
}
