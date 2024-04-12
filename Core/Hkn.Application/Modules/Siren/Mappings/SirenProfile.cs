using AutoMapper;
using Hkn.Application.Modules.Siren.Models;
using Newtonsoft.Json;

namespace Hkn.Application.Modules.Siren.Mappings;
public class SirenProfile : Profile
{
    private const string PathActivitePrincipale = "..\\..\\Infrastructure\\Hkn.Infrastructure.gouv\\Siren\\ActivitePrincipale.json";
    private const string PathNatureJuridique = "..\\..\\Infrastructure\\Hkn.Infrastructure.gouv\\Siren\\NatureJuridique.json";

    public SirenProfile()
    {
        using StreamReader readerAP = new(PathActivitePrincipale);
        string jsonAP = readerAP.ReadToEnd();
        Dictionary<string, string>? ActivitePrincipale = JsonConvert.DeserializeObject<Dictionary<string, string>>(jsonAP);

        using StreamReader readerNJ = new(PathNatureJuridique);
        string jsonNJ = readerNJ.ReadToEnd();
        Dictionary<string, Dictionary<string, string>>? NatureJuridique = JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, string>>>(jsonNJ);

        _ = CreateMap<string, ActivitePrincipale>()
            .ForMember(e => e.CodeNaf, o => o.MapFrom(n => n))
            .ForMember(e => e.Activite, o => o.MapFrom(n => (n != null && ActivitePrincipale != null) ? ActivitePrincipale[n] : null))
            .ForMember(e => e.Domaine, o => o.MapFrom(n => (n != null && ActivitePrincipale != null) ? ActivitePrincipale[n.Substring(0, 2)] : null));

        _ = CreateMap<ActivitePrincipale, ActivitePrincipale>();

        _ = CreateMap<string, NatureJuridique>()
            .ForMember(e => e.Code, o => o.MapFrom(n => n))
            .ForMember(e => e.Niveau1, o => o.MapFrom(n => (n != null && NatureJuridique != null) ? NatureJuridique["Niveau 1"][n.Substring(0, 1)] : null))
            .ForMember(e => e.Niveau2, o => o.MapFrom(n => (n != null && NatureJuridique != null) ? NatureJuridique["Niveau 2"][n.Substring(0, 2)] : null))
            .ForMember(e => e.Niveau3, o => o.MapFrom(n => (n != null && NatureJuridique != null) ? NatureJuridique["Niveau 3"][n] : null));

        _ = CreateMap<NatureJuridique, NatureJuridique>();
    }
}