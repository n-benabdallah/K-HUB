using AutoMapper;
using Hkn.Application.Modules.Siren.Models;
using Hkn.Infrastructure.Data.Siren.Models;

namespace Hkn.Application.Modules.Siren.Mappings;
public class SirenProfile : Profile
{
    public SirenProfile()
    {
        _ = CreateMap<Etablissement, CoordonneesPostales>();
    }
}