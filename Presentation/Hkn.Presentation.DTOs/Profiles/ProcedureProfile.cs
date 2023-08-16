using AutoMapper;
using Hkn.Application.Modules.Taches.Models;

namespace Hkn.Presentation.DTOs.Profiles;

public class ProcedureProfile : Profile
{
    public ProcedureProfile()
    {
        CreateMap<ProcedureDTO, Procedure>()
            .ForMember(m => m.CreatedAt, dto => dto.Ignore())
            .ForMember(m => m.CreatedBy, dto => dto.Ignore())
            .ForMember(m => m.CreatedById, dto => dto.Ignore())
            .ReverseMap();
    }
}
