using AutoMapper;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Domain.Modules.Notes.Entities;

namespace Hkn.Module.Notes.Mappings;
public class NoteProfile : Profile
{
    public NoteProfile()
    {
        _ = CreateMap<NoteEntity, Note>()
            .ForMember(e => e.Id, o => o.MapFrom(n => n.ApplicationId))
            .ForMember(e => e.ModuleId, o => o.MapFrom(n => n.Id))
            .ForMember(e => e.Statut, o => o.MapFrom(n => n.Statut))
            .ForMember(e => e.Criticite, o => o.MapFrom(n => n.Criticite))
            .ForMember(e => e.Visibilite, o => o.MapFrom(n => n.Visibilite))
            .ForMember(e => e.Commentaire, o => o.MapFrom(n => n.Commentaire))
            .ForMember(e => e.PublicationDate, o => o.MapFrom(n => n.PublicationDate));

        _ = CreateMap<Note, NoteEntity>()
            .ForMember(e => e.ApplicationId, o => o.MapFrom(n => n.Id))
            .ForMember(e => e.Id, o => o.MapFrom(n => n.ModuleId))
            .ForMember(e => e.Statut, o => o.MapFrom(n => n.Statut))
            .ForMember(e => e.Criticite, o => o.MapFrom(n => n.Criticite))
            .ForMember(e => e.Visibilite, o => o.MapFrom(n => n.Visibilite))
            .ForMember(e => e.Commentaire, o => o.MapFrom(n => n.Commentaire))
            .ForMember(e => e.PublicationDate, o => o.MapFrom(n => n.PublicationDate))
            .ForMember(e => e.CreationDate, opt => opt.Ignore())
            .ForMember(e => e.ModificationDate, opt => opt.Ignore())
            .ForMember(e => e.SuppressionDate, opt => opt.Ignore())
            .ForMember(e => e.EstSupprime, opt => opt.Ignore())
            .ForMember(e => e.SuppressionToken, opt => opt.Ignore());
    }
}
