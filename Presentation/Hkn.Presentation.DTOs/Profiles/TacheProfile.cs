using AutoMapper;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Presentation.DTOs.Modules.Taches;

namespace Hkn.Presentation.DTOs.Profiles;

public class TacheProfile : Profile
{
    public TacheProfile()
    {
        CreateMap<TacheDTO, Tache>()
            .ForMember(m => m.CreationDate, dto => dto.Ignore())
            .ReverseMap();
    }
}
