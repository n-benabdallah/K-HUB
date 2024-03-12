using AutoMapper;
using Hkn.Application.Application.LiaisonsNotes.Features;
using Hkn.Application.Application.LiaisonsNotes.Models;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Domain.Application.LiaisonsNotes.Entities;

namespace Hkn.Application.Application.LiaisonsNotes.Mappings;
public class LiaisonNotesProfile : Profile
{
    public LiaisonNotesProfile()
    {
        _ = CreateMap<LiaisonNotesEntity, LiaisonNotes>()
            .ReverseMap();

        _ = CreateMap<CreerNoteCommand, LiaisonNotes>()
            .ReverseMap();
        // TODO : bouger le mappeur du filtre dans un fichier à part pour propreté
        _ = CreateMap<LiaisonNotes, LiaisonNotesFiltre>()
            .ReverseMap();
        _ = CreateMap<RecupererLiaisonNotesCoucheMetierQuery, LiaisonNotesFiltre>()
            .ReverseMap();
    }
}
