using AutoMapper;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Presentation.DTOs.Commun;
using Hkn.Presentation.DTOs.Modules.Taches;

namespace Hkn.Presentation.DTOs.Profiles;

public class TacheProfile : Profile
{
    public TacheProfile()
    {
        CreateMap<TacheDTO, Tache>()
            .ForMember(m => m.Id, dto => dto.Ignore())
            .ConfigureAuditable()
            .ConfigureSupprimable()
            .ReverseMap();

        CreateMap<EquipeDTO, Equipe>()
            .ForMember(m => m.Id, dto => dto.Ignore())
            .ConfigureAuditable()
            .ConfigureSupprimable()
            .ReverseMap();

        CreateMap<MembreDTO, Membre>()
            .ForMember(m => m.Id, dto => dto.Ignore())
            .ConfigureAuditable()
            .ConfigureSupprimable()
            .ReverseMap();
    }
}
