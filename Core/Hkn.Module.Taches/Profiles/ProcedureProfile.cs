using AutoMapper;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Domain.Notes;
using Hkn.Domain.Taches;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Module.Taches.Profiles
{
    public class ProcedureProfile : Profile
    {
        public ProcedureProfile()
        {
            _ = CreateMap<ProcedureEntity, Procedure>()
            .ReverseMap();
        }
    }
}
