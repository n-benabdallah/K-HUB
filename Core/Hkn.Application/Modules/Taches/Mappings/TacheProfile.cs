using AutoMapper;
using Hkn.Application.Modules.Taches.Features;
using Hkn.Application.Modules.Taches.Models;

namespace Hkn.Application.Modules.Taches.Mappings;
public class TacheProfile : Profile
{
    public TacheProfile()
    {
        _ = CreateMap<CreerTacheCommand, Tache>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ForMember(e => e.ExterneId, opt => opt.Ignore())
            .ForMember(e => e.PublicationDate, opt => opt.Ignore())
            .ForMember(e => e.AffectationDate, opt => opt.Ignore())
            .ForMember(e => e.DebutTraitementDate, opt => opt.Ignore())
            .ForMember(e => e.FinTraitementDate, opt => opt.Ignore())
            .ForMember(e => e.LiaisonsNotes, opt => opt.Ignore());
    }
}
