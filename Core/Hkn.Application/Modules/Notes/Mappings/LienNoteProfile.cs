using AutoMapper;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Domain.Application.LienNotes.Entities;
using Hkn.Domain.Application.LienNotes.Enums;

namespace Hkn.Application.Modules.Notes.Mappings;
public class LienNoteProfile : Profile
{
    public LienNoteProfile()
    {
        _ = CreateMap<LienNoteEntity, LienNote>()
            .ForMember(e => e.Note, opt => opt.Ignore())
            .ReverseMap();

        _ = CreateMap<CreerNoteCommand, LienNote>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ForMember(e => e.ModuleId, opt => opt.Ignore())
            .ForMember(e => e.CreationDate, opt => opt.Ignore())
            .ForMember(e => e.ModificationDate, opt => opt.Ignore())
            .ForMember(e => e.EstSupprime, opt => opt.Ignore())
            .ForMember(e => e.SuppressionDate, opt => opt.Ignore())
            .ForMember(e => e.SuppressionToken, opt => opt.Ignore())
            .ForMember(e => e.Note, o => o.MapFrom(n => n))
            .ForMember(e => e.CreationUserId, opt => opt.Ignore())
            .ForMember(e => e.ModificationUserId, opt => opt.Ignore())
            .ForMember(e => e.SuppressionUserId, opt => opt.Ignore());

        _ = CreateMap<LienNoteCoucheMetier, LienNoteCoucheMetierEnum>()
            .ReverseMap();

        _ = CreateMap<LienNoteModule, LienNoteModuleEnum>()
            .ReverseMap();
    }
}
