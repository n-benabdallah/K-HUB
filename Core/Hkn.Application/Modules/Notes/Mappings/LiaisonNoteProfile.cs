using AutoMapper;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Domain.Modules.Notes.Entities;
using Hkn.Domain.Modules.Notes.Enums;

namespace Hkn.Application.Modules.Notes.Mappings;
public class LiaisonNoteProfile : Profile
{
    public LiaisonNoteProfile()
    {
        _ = CreateMap<LiaisonNoteEntity, LiaisonNote>()
            .ForMember(e => e.Note, opt => opt.Ignore())
            .ReverseMap();

        _ = CreateMap<CreerNoteCommand, LiaisonNote>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ForMember(e => e.ExterneSystemeId, opt => opt.Ignore())
            .ForMember(e => e.CreationDate, opt => opt.Ignore())
            .ForMember(e => e.ModificationDate, opt => opt.Ignore())
            .ForMember(e => e.EstSupprime, opt => opt.Ignore())
            .ForMember(e => e.SuppressionDate, opt => opt.Ignore())
            .ForMember(e => e.Note, o => o.MapFrom(n => n));

        _ = CreateMap<LiaisonNoteCoucheMetier, LiaisonNoteCoucheMetierEnum>()
            .ReverseMap();

        _ = CreateMap<LiaisonNoteExterneSysteme, LiaisonNoteExterneSystemeEnum>()
            .ReverseMap();
    }
}
