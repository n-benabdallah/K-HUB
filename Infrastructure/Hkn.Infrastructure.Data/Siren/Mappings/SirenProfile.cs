using AutoMapper;
using Hkn.Application.Modules.Siren.Enums;
using Hkn.Application.Modules.Siren.Models;
using Hkn.Infrastructure.Data.Siren.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Hkn.Infrastructure.Data.Siren.Mappings;
public class SirenProfile : Profile
{
    private const string NonDiffusible = "[NON-DIFFUSIBLE]";
    private const string ND = "[ND]";
    private const string PersonneMorale = "personne morale";
    private const string PersonnePhysique = "personne physique";

    private EtatAdministratifEnum? EtatAdministratif(string? chaine)
    {
        if (chaine == "A")
            return EtatAdministratifEnum.Active;

        if (chaine == "C")
            return EtatAdministratifEnum.Cessee;

        if (chaine == "F")
            return EtatAdministratifEnum.Fermee;

        return null;
    }

    private StatutDiffusionEnum? Diffusion(string? chaine)
    {
        if (chaine == "O")
            return StatutDiffusionEnum.Ouverte;

        if (chaine == "P")
            return StatutDiffusionEnum.Partielle;

        return null;

    }

    public SirenProfile()
    {
        var basePath = AppContext.BaseDirectory;
        var settingsDir = Path.Combine(basePath, "Siren", "Settings");

        var pathEffectif = Path.Combine(settingsDir, "TrancheEffectif.json");
        var pathActivitePrincipale = Path.Combine(settingsDir, "ActivitePrincipale.json");
        var pathNatureJuridique = Path.Combine(settingsDir, "NatureJuridique.json");

        using StreamReader readerE = new(pathEffectif);
        string jsonE = readerE.ReadToEnd();
        Dictionary<string, string>? trancheEffectif = JsonConvert.DeserializeObject<Dictionary<string, string>>(jsonE);

        using StreamReader readerAP = new(pathActivitePrincipale);
        string jsonAP = readerAP.ReadToEnd();
        Dictionary<string, string>? activitePrincipale = JsonConvert.DeserializeObject<Dictionary<string, string>>(jsonAP);

        using StreamReader readerNJ = new(pathNatureJuridique);
        string jsonNJ = readerNJ.ReadToEnd();
        Dictionary<string, Dictionary<string, string>>? natureJuridique =
            JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, string>>>(jsonNJ);

        // Premier mapping : siren vers siren
        // On enlève les Non-Diffusible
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
        _ = CreateMap<SirenSiege, Siege>()
            .ForMember(e => e.ActivitePrincipale, o => o.MapFrom(n => n))
            .ForMember(e => e.CreationDate, o => o.MapFrom(n => n.DateCreation))
            .ForMember(e => e.DebutActiviteDate, o => o.MapFrom(n => n.DateDebutActivite))
            .ForMember(e => e.FermetureDate, o => o.MapFrom(n => n.DateFermeture))
            .ForMember(e => e.EstSiege, o => o.MapFrom(n => n.EstSiege))
            .ForMember(e => e.EtatAdministratif, o => o.MapFrom(n => EtatAdministratif(n.EtatAdministratif)))
            .ForMember(e => e.NomCommercial, o => o.MapFrom(n => n.NomCommercial))
            .ForMember(e => e.Siret, o => o.MapFrom(n => n.Siret))
            .ForMember(e => e.StatutDiffusionEtablissement, o => o.MapFrom(n => Diffusion(n.StatutDiffusionEtablissement)))
            .ForMember(e => e.CoordonneesPostales, o => o.MapFrom(n => n))
            .ForMember(e => e.EffectifSalarie, o => o.MapFrom(n => n));

        _ = CreateMap<SirenSiege, ActivitePrincipale>()
            .ForMember(e => e.Section, o => o.Ignore())
            .ForMember(e => e.CodeNaf, o => o.MapFrom(n => n.ActivitePrincipale))
            .ForMember(e => e.Activite, o => o.MapFrom(n => (n.ActivitePrincipale != null && activitePrincipale != null) ? activitePrincipale[n.ActivitePrincipale] : null))
            .ForMember(e => e.Domaine, o => o.MapFrom(n => (n.ActivitePrincipale != null && activitePrincipale != null) ? activitePrincipale[n.ActivitePrincipale.Substring(0, 2)] : null))
            ;

        _ = CreateMap<SirenSiege, EffectifSalarie>()
            .ForMember(e => e.TrancheEffectif, o => o.MapFrom(n => n.TrancheEffectifSalarie))
            .ForMember(e => e.Effectif, o => o.MapFrom(n => trancheEffectif != null && n.TrancheEffectifSalarie != null ? trancheEffectif[n.TrancheEffectifSalarie] : null))
            .ForMember(e => e.Annee, opt => opt.Condition(n => n != null))
            .ForMember(e => e.Annee, o => o.MapFrom(n => Convert.ToInt32(n.AnneeTrancheEffectifSalarie)));

        _ = CreateMap<SirenSiege, CoordonneesPostales>()
            .ForMember(e => e.Cedex, o => o.MapFrom(n => n.Cedex))
            .ForMember(e => e.CodePaysEtranger, o => o.MapFrom(n => n.CodePaysEtranger))
            .ForMember(e => e.ComplementAdresse, o => o.MapFrom(n => n.ComplementAdresse))
            .ForMember(e => e.CodeCommune, o => o.MapFrom(n => n.Commune))
            .ForMember(e => e.LibelleCommune, o => o.MapFrom(n => n.LibelleCommune))
            .ForMember(e => e.CodePostal, o => o.MapFrom(n => n.CodePostal))
            .ForMember(e => e.Adresse, o => o.MapFrom(n => n.Adresse))
            .ForMember(e => e.LibelleVoie, o => o.MapFrom(n => n.LibelleVoie))
            .ForMember(e => e.NumeroVoie, o => o.MapFrom(n => Convert.ToInt32(n.NumeroVoie)))
            .ForMember(e => e.TypeVoie, o => o.MapFrom(n => n.TypeVoie))
            .ForMember(e => e.Latitude, o => o.MapFrom(n => n.Latitude))
            .ForMember(e => e.Longitude, o => o.MapFrom(n => n.Longitude))
            .ForMember(e => e.Bis, o => o.MapFrom(n => n.IndiceRepetition));

        _ = CreateMap<SirenDirigeant, Dirigeant>()
            .ForMember(e => e.TypeDirigeant, o => o.MapFrom(n => n.TypeDirigeant))
            .ForMember(e => e.Qualite, o => o.MapFrom(n => n.Qualite))
            .ForMember(e => e.PersonneMorale, opt => opt.Condition(src => src.TypeDirigeant == PersonneMorale))
            .ForMember(e => e.PersonnePhysique, opt => opt.Condition(src => src.TypeDirigeant == PersonnePhysique))
            .ForMember(e => e.PersonneMorale, o => o.MapFrom(n => n))
            .ForMember(e => e.PersonnePhysique, o => o.MapFrom(n => n));

        _ = CreateMap<SirenDirigeant, PersonneMorale>()
            .ForMember(e => e.Siren, o => o.MapFrom(n => n.Siren))
            .ForMember(e => e.Denomination, o => o.MapFrom(n => n.Denomination));

        _ = CreateMap<SirenDirigeant, PersonnePhysique>()
            .ForMember(e => e.Nom, o => o.MapFrom(n => n.Nom))
            .ForMember(e => e.Prenoms, o => o.MapFrom(n => n.Prenoms))
            .ForMember(e => e.AnneeNaissance, o => o.MapFrom(n => n.AnneeNaissance))
            .ForMember(e => e.DateNaissance, o => o.MapFrom(n => n.DateNaissance))
            .ForMember(e => e.Nationalite, o => o.MapFrom(n => n.Nationalite));

        _ = CreateMap<SirenEtablissement, Etablissement>()
            .ForMember(e => e.ActivitePrincipale, o => o.MapFrom(n => n))
            .ForMember(e => e.CoordonneesPostales, o => o.MapFrom(n => n))
            .ForMember(e => e.CreationDate, o => o.MapFrom(n => n.DateCreation))
            .ForMember(e => e.DebutActiviteDate, o => o.MapFrom(n => n.DateDebutActivite))
            .ForMember(e => e.FermetureDate, o => o.MapFrom(n => n.DateFermeture))
            .ForMember(e => e.EstSiege, o => o.MapFrom(n => n.EstSiege))
            .ForMember(e => e.EtatAdministratif, o => o.MapFrom(n => EtatAdministratif(n.EtatAdministratif)))
            .ForMember(e => e.NomCommercial, o => o.MapFrom(n => n.NomCommercial))
            .ForMember(e => e.Siret, o => o.MapFrom(n => n.Siret))
            .ForMember(e => e.StatutDiffusionEtablissement, o => o.MapFrom(n => Diffusion(n.StatutDiffusionEtablissement)))
            .ForMember(e => e.EffectifSalarie, o => o.MapFrom(n => n));

        _ = CreateMap<SirenEtablissement, EffectifSalarie>()
            .ForMember(e => e.TrancheEffectif, o => o.MapFrom(n => n.TrancheEffectifSalarie))
            .ForMember(e => e.Effectif, o => o.MapFrom(n => trancheEffectif != null && n.TrancheEffectifSalarie != null ? trancheEffectif[n.TrancheEffectifSalarie] : null))
            .ForMember(e => e.Annee, o => o.MapFrom(n => Convert.ToInt32(n.AnneeTrancheEffectifSalarie)));

        _ = CreateMap<SirenEtablissement, ActivitePrincipale>()
            .ForMember(e => e.Section, o => o.Ignore())
            .ForMember(e => e.CodeNaf, o => o.MapFrom(n => n.ActivitePrincipale))
            .ForMember(e => e.Activite, o => o.MapFrom(n => (n.ActivitePrincipale != null && activitePrincipale != null) ? activitePrincipale[n.ActivitePrincipale] : null))
            .ForMember(e => e.Domaine, o => o.MapFrom(n => (n.ActivitePrincipale != null && activitePrincipale != null) ? activitePrincipale[n.ActivitePrincipale.Substring(0, 2)] : null));

        _ = CreateMap<SirenEtablissement, CoordonneesPostales>()
            .ForMember(e => e.CodeCommune, o => o.MapFrom(n => n.Commune))
            .ForMember(e => e.LibelleCommune, o => o.MapFrom(n => n.LibelleCommune))
            .ForMember(e => e.CodePostal, o => o.MapFrom(n => n.CodePostal))
            .ForMember(e => e.Adresse, o => o.MapFrom(n => n.Adresse))
            .ForMember(e => e.Latitude, o => o.MapFrom(n => n.Latitude))
            .ForMember(e => e.Longitude, o => o.MapFrom(n => n.Longitude))
            .ForMember(e => e.NumeroVoie, o => o.Ignore())
            .ForMember(e => e.Bis, o => o.Ignore())
            .ForMember(e => e.TypeVoie, o => o.Ignore())
            .ForMember(e => e.LibelleVoie, o => o.Ignore())
            .ForMember(e => e.ComplementAdresse, o => o.Ignore())
            .ForMember(e => e.Cedex, o => o.Ignore())
            .ForMember(e => e.CodePaysEtranger, o => o.Ignore());

        _ = CreateMap<SirenResult, Societe>()
            .ForMember(e => e.Siren, o => o.MapFrom(n => n.Siren))
            .ForMember(e => e.Nom, o => o.MapFrom(n => n.NomRaisonSociale ?? n.NomComplet))
            .ForMember(e => e.NombreEtablissements, o => o.MapFrom(n => n.NombreEtablissements))
            .ForMember(e => e.NombreEtablissementsOuverts, o => o.MapFrom(n => n.NombreEtablissementsOuverts))
            .ForMember(e => e.Siege, o => o.MapFrom(n => n.Siege))
            .ForMember(e => e.ActivitePrincipale, o => o.MapFrom(n => n))
            .ForMember(e => e.CategorieSociete, o => o.MapFrom(n => n))
            .ForMember(e => e.CreationDate, o => o.MapFrom(n => n.DateCreation))
            .ForMember(e => e.FermetureDate, o => o.MapFrom(n => n.DateFermeture))
            .ForMember(e => e.Dirigeants, o => o.MapFrom(n => n.Dirigeants))
            .ForMember(e => e.EtatAdministratif, o => o.MapFrom(n => EtatAdministratif(n.EtatAdministratif)))
            .ForMember(e => e.NatureJuridique, o => o.MapFrom(n => n))
            .ForMember(e => e.EffectifSalarie, o => o.MapFrom(n => n))
            .ForMember(e => e.StatutDiffusion, o => o.MapFrom(n => Diffusion(n.StatutDiffusion)))
            .ForMember(e => e.Finances, o => o.MapFrom(n => n.FinancesParAnnee));

        _ = CreateMap<SirenResult, CategorieSociete>()
            .ForMember(e => e.Categorie, o => o.MapFrom(n => n.CategorieEntreprise))
            .ForMember(e => e.Annee, o => o.MapFrom(n => Convert.ToInt32(n.AnneeCategorieEntreprise)));

        _ = CreateMap<SirenResult, EffectifSalarie>()
            .ForMember(e => e.TrancheEffectif, o => o.MapFrom(n => n.TrancheEffectifSalarie))
            .ForMember(e => e.Effectif, o => o.MapFrom(n => trancheEffectif != null && n.TrancheEffectifSalarie != null ? trancheEffectif[n.TrancheEffectifSalarie] : null))
            .ForMember(e => e.Annee, o => o.MapFrom(n => Convert.ToInt32(n.AnneeTrancheEffectifSalarie)));

        _ = CreateMap<SirenResult, ActivitePrincipale>()
            .ForMember(e => e.Section, o => o.MapFrom(n => (n.SectionActivitePrincipale != null && activitePrincipale != null) ? activitePrincipale["SECTION " + n.SectionActivitePrincipale] : null))
            .ForMember(e => e.CodeNaf, o => o.MapFrom(n => n.ActivitePrincipale))
            .ForMember(e => e.Activite, o => o.MapFrom(n => (n.ActivitePrincipale != null && activitePrincipale != null) ? activitePrincipale[n.ActivitePrincipale] : null))
            .ForMember(e => e.Domaine, o => o.MapFrom(n => (n.ActivitePrincipale != null && activitePrincipale != null) ? activitePrincipale[n.ActivitePrincipale.Substring(0, 2)] : null));

        _ = CreateMap<SirenResult, NatureJuridique>()
            .ForMember(e => e.Code, o => o.MapFrom(n => n.NatureJuridique))
            .ForMember(e => e.Niveau1, o => o.MapFrom(n =>
                n.NatureJuridique != null
                && natureJuridique != null
                && n.NatureJuridique.Length >= 1
                && natureJuridique["Niveau 1"].ContainsKey(n.NatureJuridique.Substring(0, 1))
                    ? natureJuridique["Niveau 1"][n.NatureJuridique.Substring(0, 1)]
                    : null
            ))
            .ForMember(e => e.Niveau2, o => o.MapFrom(n =>
                n.NatureJuridique != null
                && natureJuridique != null
                && n.NatureJuridique.Length >= 2
                && natureJuridique["Niveau 2"].ContainsKey(n.NatureJuridique.Substring(0, 2))
                    ? natureJuridique["Niveau 2"][n.NatureJuridique.Substring(0, 2)]
                    : null
            ))
            .ForMember(e => e.Niveau3, o => o.MapFrom(n =>
                n.NatureJuridique != null
                && natureJuridique != null
                && natureJuridique["Niveau 3"].ContainsKey(n.NatureJuridique)
                    ? natureJuridique["Niveau 3"][n.NatureJuridique]
                    : null
            ));

        _ = CreateMap<JToken, SirenFinanceParAnnee>()
            .ForMember(e => e.Annee, o => o.MapFrom(n => n.Path))
            .ForMember(e => e.ChiffreAffaire, o => o.MapFrom(n => n.First()["ca"]))
            .ForMember(e => e.ResultatNet, o => o.MapFrom(n => n.First()["resultat_net"]));

        _ = CreateMap<SirenFinanceParAnnee, FinanceParAnnee>()
            .ForMember(e => e.Annee, o => o.AddTransform(n => Convert.ToInt32(n)));
    }
}
