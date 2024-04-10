using AutoMapper;
using Hkn.Application.Modules.Siren.Models;
using Hkn.Infrastructure.Data.Siren.Models;
using Newtonsoft.Json;

namespace Hkn.Infrastructure.Data.Siren.Mappings;
public class SirenProfile : Profile
{
    private const string Path = "..\\..\\Infrastructure\\Hkn.Infrastructure.gouv\\Siren\\ActivitePrincipale.json";

    public SirenProfile()
    {
        using StreamReader r = new(Path);
        string json = r.ReadToEnd();
        Dictionary<string, string>? ActivitePrincipale = JsonConvert.DeserializeObject<Dictionary<string, string>>(json);

        _ = CreateMap<Etablissement, Etablissement>()
            .ForMember(e => e.EtatAdministratif, o => o.AddTransform(n => n == "A" ? "Active" : n == "C" ? "Cessée" : n))
            .ForMember(e => e.ActivitePrincipale, o => o.AddTransform(n => string.Concat(n, " : ", n != null && ActivitePrincipale != null ? ActivitePrincipale[n] : "")));

        _ = CreateMap<Result, Societe>()
            .ForMember(e => e.EtatAdministratif, o => o.AddTransform(n => n == "A"? "Active" : n == "C" ? "Cessée" : n) )
            .ForMember(e => e.NatureJuridique, o => o.AddTransform(n => string.Concat(n, " : ", n != null ? CategoriesJuridiques.categories[n!.Substring(0, 2)] : "")))
            .ForMember(e => e.ActivitePrincipale, o => o.AddTransform(n => string.Concat(n, " : ", n != null && ActivitePrincipale != null ? ActivitePrincipale[n] : "")));

        //CreateMap<Result, Result>()
        //  .BeforeMap();
        //.AddTransform(t => t is string ? (t.Equals("[NON - DIFFUSIBLE]") ? null : t) : t);
        //.ForAllMembers(e => e.AddTransform(t => t is string ? (t.Equals("[NON - DIFFUSIBLE]") ? null : t) : t));
    }
}
