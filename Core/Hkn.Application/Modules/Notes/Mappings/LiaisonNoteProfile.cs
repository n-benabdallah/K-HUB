using AutoMapper;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Domain.Modules.LiaisonsNotes.Entities;

namespace Hkn.Application.Modules.Notes.Mappings;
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
    }
}
