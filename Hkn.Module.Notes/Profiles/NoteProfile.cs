using AutoMapper;
using Hkn.Domain.Notes;
using Hkn.Module.Notes.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Module.Notes.Profiles
{
    public class NoteProfile : Profile
    {
        public NoteProfile()
        {
            CreateMap<NoteEntity, Note>()
                .ReverseMap();
        }
    }
}
