using AutoMapper;
using Hkn.Application.Application.LiaisonsNotes.Models;
using Hkn.Application.Application.LiaisonsTaches.Models;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Taches.Features;
using Hkn.Domain.Application.LiaisonsTaches.Entities;

namespace Hkn.Application.Application.LiaisonsTaches.Mappings;
public class LiaisonTacheProfile : Profile
{
    public LiaisonTacheProfile()
    {
        _ = CreateMap<LiaisonTacheEntity, LiaisonTache>()
            .ReverseMap();

        _= CreateMap<CreerTacheCommand, LiaisonTache>()
            .ReverseMap();
    }
}
