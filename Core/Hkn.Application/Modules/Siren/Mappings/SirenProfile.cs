using AutoMapper;
using Hkn.Application.Modules.Siren.Models;

namespace Hkn.Application.Modules.Siren.Mappings;
public class SirenProfile : Profile
{
    public SirenProfile()
    {
        _ = CreateMap<Etablissement, CoordonneesPostales>();

        _ = CreateMap<Siege, Siege>()
            .ForMember(e => e.EtatAdministratif, o => o.AddTransform(n => n == "A" ? "Active" : n == "C" ? "Cessée" : n));
    }
}