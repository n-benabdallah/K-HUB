using AutoMapper;
using Hkn.Application.Modules.Siren.Models;
using Hkn.Infrastructure.Data.Siren.Models;
using Newtonsoft.Json;
using System.Linq;

namespace Hkn.Infrastructure.Data.Siren.Mappings;
public class SirenProfile : Profile
{
    private const string PathActivitePrincipale = "..\\..\\Infrastructure\\Hkn.Infrastructure.gouv\\Siren\\ActivitePrincipale.json";
    private const string PathNatureJuridique = "..\\..\\Infrastructure\\Hkn.Infrastructure.gouv\\Siren\\NatureJuridique.json";
    private const string NonDiffusible = "[NON-DIFFUSIBLE]";
    private const string ND = "[ND]";
    private const string EtatAdministratifActive = "Active";
    private const string EtatAdministratifCessee = "Cessée";

    public SirenProfile()
    {
        using StreamReader readerAP = new(PathActivitePrincipale);
        string jsonAP = readerAP.ReadToEnd();
        Dictionary<string, string>? ActivitePrincipale = JsonConvert.DeserializeObject<Dictionary<string, string>>(jsonAP);

        using StreamReader readerNJ = new(PathNatureJuridique);
        string jsonNJ = readerNJ.ReadToEnd();
        Dictionary<string, Dictionary<string, string>>? NatureJuridique = JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, string>>>(jsonNJ);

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
            .ForMember(e => e.Cedex, o => o.MapFrom(n => n.Cedex))
            .ForMember(e => e.CodePaysEtranger, o => o.MapFrom(n => n.CodePaysEtranger))
            .ForMember(e => e.ComplementAdresse, o => o.MapFrom(n => n.ComplementAdresse))
            .ForMember(e => e.MiseAJourDate, o => o.MapFrom(n => n.DateMiseAJour))
            .ForMember(e => e.Departement, o => o.MapFrom(n => n.Departement))
            .ForMember(e => e.DistributionSpeciale, o => o.MapFrom(n => n.DistributionSpeciale))
            .ForMember(e => e.LibelleCedex, o => o.MapFrom(n => n.LibelleCedex))
            .ForMember(e => e.LibelleCommuneEtranger, o => o.MapFrom(n => n.LibelleCommuneEtranger))
            .ForMember(e => e.LibellePaysEtranger, o => o.MapFrom(n => n.LibellePaysEtranger))
            .ForMember(e => e.LibelleVoie, o => o.MapFrom(n => n.LibelleVoie))
            .ForMember(e => e.NumeroVoie, o => o.MapFrom(n => n.NumeroVoie))
            .ForMember(e => e.TypeVoie, o => o.MapFrom(n => n.TypeVoie))
            .ForMember(e => e.ActivitePrincipale, o => o.AddTransform(n => n))
            .ForMember(e => e.EtatAdministratif, o => o.AddTransform(n => n == "A" ? EtatAdministratifActive : n == "C" ? EtatAdministratifCessee : n));
            //.ForMember(e => e.ActivitePrincipale, o => o.AddTransform(n => string.Concat(n, " : ", n != null && ActivitePrincipale != null ? ActivitePrincipale[n] : "")));

        _ = CreateMap<SirenSiege, CoordonneesPostales>()
            .ForMember(e => e.Cedex, o => o.MapFrom(n => n.Cedex))
            .ForMember(e => e.CodePaysEtranger, o => o.MapFrom(n => n.CodePaysEtranger))
            .ForMember(e => e.ComplementAdresse, o => o.MapFrom(n => n.ComplementAdresse))
            .ForMember(e => e.Commune, o => o.MapFrom(n => n.Commune))
            .ForMember(e => e.LibelleCommune, o => o.MapFrom(n => n.LibelleCommune))
            .ForMember(e => e.CodePostal, o => o.MapFrom(n => n.CodePostal))
            .ForMember(e => e.Adresse, o => o.MapFrom(n => n.Adresse))
            .ForMember(e => e.LibelleVoie, o => o.MapFrom(n => n.LibelleVoie))
            .ForMember(e => e.NumeroVoie, o => o.MapFrom(n => n.NumeroVoie))
            .ForMember(e => e.TypeVoie, o => o.MapFrom(n => n.TypeVoie));

        _ = CreateMap<SirenDirigeant, Dirigeant>()
            .ForMember(e => e.TypeDirigeant, o => o.MapFrom(n => n.TypeDirigeant))
            .ForMember(e => e.Qualite, o => o.MapFrom(n => n.Qualite))
            .ForMember(e => e.Siren, o => o.MapFrom(n => n.Siren))
            .ForMember(e => e.Denomination, o => o.MapFrom(n => n.Denomination))
            .ForMember(e => e.Nom, o => o.MapFrom(n => n.Nom))
            .ForMember(e => e.Prenoms, o => o.MapFrom(n => n.Prenoms))
            .ForMember(e => e.AnneeNaissance, o => o.MapFrom(n => n.AnneeNaissance))
            .ForMember(e => e.DateNaissance, o => o.MapFrom(n => n.DateNaissance))
            .ForMember(e => e.Nationalite, o => o.MapFrom(n => n.Nationalite));

        _ = CreateMap<SirenEtablissement, Etablissement>()
            .ForMember(e => e.ActivitePrincipale, o => o.MapFrom(n => n.ActivitePrincipale))
            .ForMember(e => e.AnneeTrancheEffectifSalarie, o => o.MapFrom(n => n.AnneeTrancheEffectifSalarie))
            .ForMember(e => e.Adresse, o => o.MapFrom(n => n.Adresse))
            .ForMember(e => e.CodePostal, o => o.MapFrom(n => n.CodePostal))
            .ForMember(e => e.Commune, o => o.MapFrom(n => n.Commune))
            .ForMember(e => e.CreationDate, o => o.MapFrom(n => n.DateCreation))
            .ForMember(e => e.DebutActiviteDate, o => o.MapFrom(n => n.DateDebutActivite))
            .ForMember(e => e.FermetureDate, o => o.MapFrom(n => n.DateFermeture))
            .ForMember(e => e.Epci, o => o.MapFrom(n => n.Epci))
            .ForMember(e => e.EstSiege, o => o.MapFrom(n => n.EstSiege))
            .ForMember(e => e.EtatAdministratif, o => o.MapFrom(n => n.EtatAdministratif))
            .ForMember(e => e.GeoId, o => o.MapFrom(n => n.GeoId))
            .ForMember(e => e.Latitude, o => o.MapFrom(n => n.Latitude))
            .ForMember(e => e.Longitude, o => o.MapFrom(n => n.Longitude))
            .ForMember(e => e.NomCommercial, o => o.MapFrom(n => n.NomCommercial))
            .ForMember(e => e.Region, o => o.MapFrom(n => n.Region))
            .ForMember(e => e.Siret, o => o.MapFrom(n => n.Siret))
            .ForMember(e => e.StatutDiffusionEtablissement, o => o.MapFrom(n => n.StatutDiffusionEtablissement))
            .ForMember(e => e.TrancheEffectifSalarie, o => o.MapFrom(n => n.TrancheEffectifSalarie))
            .ForMember(e => e.EtatAdministratif, o => o.AddTransform(n => n == "A" ? EtatAdministratifActive : n == "C" ? EtatAdministratifCessee : n));
        //.ForMember(e => e.ActivitePrincipale, o => o.AddTransform(n => string.Concat(n, " : ", n != null && ActivitePrincipale != null ? ActivitePrincipale[n] : "")));

        _ = CreateMap<SirenResult, Societe>()
            .ForMember(e => e.Siren, o => o.MapFrom(n => n.Siren))
            .ForMember(e => e.Nom, o => o.MapFrom(n => n.NomRaisonSociale == null ? n.NomComplet : n.NomComplet))
            .ForMember(e => e.NombreEtablissements, o => o.MapFrom(n => n.NombreEtablissements))
            .ForMember(e => e.NombreEtablissementsOuverts, o => o.MapFrom(n => n.NombreEtablissementsOuverts))
            .ForMember(e => e.Siege, o => o.MapFrom(n => n.Siege))
            .ForMember(e => e.ActivitePrincipale, o => o.MapFrom(n => n.ActivitePrincipale))
            .ForMember(e => e.CategorieEntreprise, o => o.MapFrom(n => n.CategorieEntreprise))
            .ForMember(e => e.AnneeCategorieEntreprise, o => o.MapFrom(n => n.AnneeCategorieEntreprise))
            .ForMember(e => e.CreationDate, o => o.MapFrom(n => n.DateCreation))
            .ForMember(e => e.FermetureDate, o => o.MapFrom(n => n.DateFermeture))
            .ForMember(e => e.Dirigeants, o => o.MapFrom(n => n.Dirigeants))
            .ForMember(e => e.EtatAdministratif, o => o.MapFrom(n => n.EtatAdministratif))
            .ForMember(e => e.NatureJuridique, o => o.MapFrom(n => n.NatureJuridique))
            .ForMember(e => e.TrancheEffectifSalarie, o => o.MapFrom(n => n.TrancheEffectifSalarie))
            .ForMember(e => e.AnneeTrancheEffectifSalarie, o => o.MapFrom(n => n.AnneeTrancheEffectifSalarie))
            .ForMember(e => e.StatutDiffusion, o => o.MapFrom(n => n.StatutDiffusion))
            .ForMember(e => e.EtatAdministratif, o => o.AddTransform(n => n == "A" ? EtatAdministratifActive : n == "C" ? EtatAdministratifCessee : n));
            //.ForMember(e => e.NatureJuridique, o => o.AddTransform(n => string.Concat(n, " : ", n != null ? SirenCategoriesJuridiques.categories[n.Substring(0, 2)] : "")));
        //.ForMember(e => e.ActivitePrincipale, o => o.AddTransform(n => string.Concat(n, " : ", n != null && ActivitePrincipale != null ? ActivitePrincipale[n] : "")));

        _ = CreateMap<string, ActivitePrincipale>()
            .ForMember(e => e.CodeNaf, o => o.MapFrom(n => n))
            .ForMember(e => e.Activite, o => o.MapFrom(n => (n != null && ActivitePrincipale != null) ? ActivitePrincipale[n] : null))
            //.ForMember(e => e.Section, o => o.Ignore())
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
