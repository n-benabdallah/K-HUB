using AutoMapper;
using Hkn.Application.Modules.Siren.Models;
using Hkn.Infrastructure.Data.Siren.Models;
using Newtonsoft.Json;

namespace Hkn.Infrastructure.Data.Siren.Mappings;
public class SirenProfile : Profile
{
    private const string Path = "..\\..\\Infrastructure\\Hkn.Infrastructure.gouv\\Siren\\ActivitePrincipale.json";
    private const string NonDiffusible = "[NON-DIFFUSIBLE]";
    private const string ND = "[ND]";
    private const string EtatAdministratifActive = "Active";
    private const string EtatAdministratifCessee = "Cessée";

    public SirenProfile()
    {
        using StreamReader r = new(Path);
        string json = r.ReadToEnd();
        Dictionary<string, string>? ActivitePrincipale = JsonConvert.DeserializeObject<Dictionary<string, string>>(json);

        // Premier mapping : siren vers siren
        CreateMap<SirenResult, SirenResult>()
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

        CreateMap<SirenEtablissement, SirenEtablissement>()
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

        CreateMap<SirenSiege, SirenSiege>()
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
        
        CreateMap<SirenDirigeant, SirenDirigeant>()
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

        // Mappings siren vers appli
        CreateMap<SirenSiege, Siege>()
            .ForMember(e => e.EtatAdministratif, o => o.AddTransform(n => n == "A" ? EtatAdministratifActive : n == "C" ? EtatAdministratifCessee : n))
            .ForMember(e => e.ActivitePrincipale, o => o.AddTransform(n => string.Concat(n, " : ", n != null && ActivitePrincipale != null ? ActivitePrincipale[n] : "")));

        CreateMap<SirenSiege, CoordonneesPostales>();

        CreateMap<SirenDirigeant, Dirigeant>();

        CreateMap<SirenEtablissement, Etablissement>()
            .ForMember(e => e.EtatAdministratif, o => o.AddTransform(n => n == "A" ? EtatAdministratifActive : n == "C" ? EtatAdministratifCessee : n))
            .ForMember(e => e.ActivitePrincipale, o => o.AddTransform(n => string.Concat(n, " : ", n != null && ActivitePrincipale != null ? ActivitePrincipale[n] : "")));

        CreateMap<SirenResult, Societe>()
            .ForMember(e => e.EtatAdministratif, o => o.AddTransform(n => n == "A" ? EtatAdministratifActive : n == "C" ? EtatAdministratifCessee : n))
            .ForMember(e => e.NatureJuridique, o => o.AddTransform(n => string.Concat(n, " : ", n != null ? SirenCategoriesJuridiques.categories[n.Substring(0, 2)] : "")))
            .ForMember(e => e.ActivitePrincipale, o => o.AddTransform(n => string.Concat(n, " : ", n != null && ActivitePrincipale != null ? ActivitePrincipale[n] : "")));
            /*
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
