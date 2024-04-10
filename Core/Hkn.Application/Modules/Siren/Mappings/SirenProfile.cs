using AutoMapper;
using Hkn.Application.Modules.Siren.Models;
using Newtonsoft.Json;

namespace Hkn.Application.Modules.Siren.Mappings;
public class SirenProfile : Profile
{
    private const string Path = "..\\..\\Infrastructure\\Hkn.Infrastructure.gouv\\Siren\\ActivitePrincipale.json";
    public SirenProfile()
    {
        using StreamReader r = new(Path);
        string json = r.ReadToEnd();
        Dictionary<string, string>? ActivitePrincipale = JsonConvert.DeserializeObject<Dictionary<string, string>>(json);

        _ = CreateMap<Etablissement, CoordonneesPostales>();

        _ = CreateMap<Siege, Siege>()
            .ForMember(e => e.EtatAdministratif, o => o.AddTransform(n => n == "A" ? "Active" : n == "C" ? "Cessée" : n))
            .ForMember(e => e.ActivitePrincipale, o => o.AddTransform(n => string.Concat(n, " : ", n != null && ActivitePrincipale != null ? ActivitePrincipale[n] : "")));
    }
}