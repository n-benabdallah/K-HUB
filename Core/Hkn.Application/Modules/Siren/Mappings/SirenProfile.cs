using AutoMapper;
using Hkn.Application.Modules.Siren.Models;
using Newtonsoft.Json;

namespace Hkn.Application.Modules.Siren.Mappings;
public class SirenProfile : Profile
{
    private const string Path = "..\\..\\Infrastructure\\Hkn.Infrastructure.gouv\\Siren\\ActivitePrincipale.json";
    private const string NonDiffusible = "[NON-DIFFUSIBLE]";
    private const string ND = "[ND]";

    public SirenProfile()
    {
        using StreamReader r = new(Path);
        string json = r.ReadToEnd();
        Dictionary<string, string>? ActivitePrincipale = JsonConvert.DeserializeObject<Dictionary<string, string>>(json);
        /*
        CreateMap<Etablissement, CoordonneesPostales>()
            .ForAllMembers(opts =>
            {
                opts.Condition((src, dest, srcMember) => (
                srcMember is not string ||
                !(
                    ((string)srcMember).Contains(NonDiffusible) ||
                    ((string)srcMember).Contains(ND))
                 )
                );
            });
        
        CreateMap<Siege, Siege>()
            .ForMember(e => e.EtatAdministratif, o => o.AddTransform(n => n == "A" ? Etablissement.EtatAdministratifActive : n == "C" ? Etablissement.EtatAdministratifCessee : n))
            .ForMember(e => e.ActivitePrincipale, o => o.AddTransform(n => string.Concat(n, " : ", n != null && ActivitePrincipale != null ? ActivitePrincipale[n] : "")))
            .ForAllMembers(opts =>
            {
                opts.Condition((src, dest, srcMember) => (
                srcMember is not string ||
                !(
                    ((string)srcMember).Contains(NonDiffusible) ||
                    ((string)srcMember).Contains(ND))
                 )
                );
            });
        */
    }
}