using AutoMapper;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Presentation.DTOs;

namespace Hkn.Presentation.WebApi.Profiles
{
    public class NoteProfile : Profile
    {
        public NoteProfile()
        {
            CreateMap<NoteDTO, Note>()
                .ForMember(m => m.CreatedAt, dto => dto.Ignore())
                .ForMember(m => m.CreatedBy, dto => dto.Ignore())
                .ForMember(m => m.CreatedById, dto => dto.Ignore())
                .ReverseMap();
        }
    }
}
