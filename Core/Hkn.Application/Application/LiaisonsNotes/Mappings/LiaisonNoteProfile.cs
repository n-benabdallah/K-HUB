using AutoMapper;
using Hkn.Application.Application.LiaisonsNotes.Features;
using Hkn.Application.Application.LiaisonsNotes.Models;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Domain.Application.LiaisonsNotes.Entities;

namespace Hkn.Application.Application.LiaisonsNotes.Mappings;
public class LiaisonNoteProfile : Profile
{
    public LiaisonNoteProfile()
    {
        _ = CreateMap<LiaisonNoteEntity, LiaisonNote>()
            .ReverseMap();

        _ = CreateMap<CreerNoteCommand, LiaisonNote>()
            .ReverseMap();
        // TODO : bouger le mappeur du filtre dans un fichier à part pour propreté
        _ = CreateMap<LiaisonNote, LiaisonNoteFiltre>()
            .ReverseMap();
        _ = CreateMap<RecupererLiaisonNotesCoucheMetierQuery, LiaisonNoteFiltre>()
            .ReverseMap();
    }
}
