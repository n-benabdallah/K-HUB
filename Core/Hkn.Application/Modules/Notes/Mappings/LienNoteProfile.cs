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
            .ForMember(e => e.Id, o => o.MapFrom(n => n.Id))
            .ForMember(e => e.ModuleId, o => o.MapFrom(n => n.ModuleId))
            .ForMember(e => e.Module, o => o.MapFrom(n => n.Module))
            .ForMember(e => e.CoucheMetier, o => o.MapFrom(n => n.CoucheMetier))
            .ForMember(e => e.CoucheMetierId, o => o.MapFrom(n => n.CoucheMetierId))
            .ForMember(e => e.Note, opt => opt.Ignore())
            .ForMember(e => e.CreationDate, o => o.MapFrom(n => n.CreationDate))
            .ForMember(e => e.ModificationDate, o => o.MapFrom(n => n.ModificationDate))
            .ForMember(e => e.SuppressionDate, o => o.MapFrom(n => n.SuppressionDate))
            .ForMember(e => e.EstSupprime, o => o.MapFrom(n => n.EstSupprime))
            .ForMember(e => e.SuppressionToken, o => o.MapFrom(n => n.SuppressionToken))
            .ForMember(e => e.CreationUserId, o => o.MapFrom(n => n.CreationUserId))
            .ForMember(e => e.ModificationUserId, o => o.MapFrom(n => n.ModificationUserId))
            .ForMember(e => e.SuppressionUserId, o => o.MapFrom(n => n.SuppressionUserId));

        _ = CreateMap<LienNote, LienNoteEntity>()
           .ForMember(e => e.Id, opt => opt.Ignore())
            .ForMember(e => e.ModuleId, o => o.MapFrom(n => n.ModuleId))
            .ForMember(e => e.Module, o => o.MapFrom(n => n.Module))
            .ForMember(e => e.CoucheMetier, o => o.MapFrom(n => n.CoucheMetier))
            .ForMember(e => e.CoucheMetierId, o => o.MapFrom(n => n.CoucheMetierId))
            .ForMember(e => e.CreationDate, opt => opt.Ignore())
            .ForMember(e => e.ModificationDate, opt => opt.Ignore())
            .ForMember(e => e.SuppressionDate, opt => opt.Ignore())
            .ForMember(e => e.EstSupprime, opt => opt.Ignore())
            .ForMember(e => e.SuppressionToken, opt => opt.Ignore())
            .ForMember(e => e.CreationUserId, opt => opt.Ignore())
            .ForMember(e => e.ModificationUserId, opt => opt.Ignore())
            .ForMember(e => e.SuppressionUserId, opt => opt.Ignore());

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
