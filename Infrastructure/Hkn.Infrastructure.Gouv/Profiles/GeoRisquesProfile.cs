using AutoMapper;
using Hkn.Application.Common.Models.RisquesGeographiques;

namespace Hkn.Infrastructure.Gouv.Profiles;

public class GeoRisquesProfile : Profile
{
    public GeoRisquesProfile()
    {
        CreateMap<GeoRisques.ZonageSismique, RisqueSismique>()
            .ForMember(d => d.CodeInsee, s => s.MapFrom(x => x.Code_insee))
            .ForMember(d => d.ZoneSismisite, s => s.MapFrom(x => x.Zone_sismicite))
            .ForMember(d => d.CodeZone, s => s.MapFrom(x => x.Code_zone))
            .ForMember(d => d.LibelleCommune, s => s.MapFrom(x => x.Libelle_commune));

        CreateMap<GeoRisques.Azi, RisqueInondation>()
            .ForMember(d => d.CodeInsee, s => s.MapFrom(x => x.Code_insee))
            .ForMember(d => d.LibelleCommune, s => s.MapFrom(x => x.Libelle_commune))
            .ForMember(d => d.LibelleAzi, s => s.MapFrom(x => x.Libelle_azi))
            .ForMember(d => d.CodeNationalAzi, s => s.MapFrom(x => x.Code_national_azi))
            .ForMember(d => d.ListeLibelleRisque, s => s.MapFrom(x => x.Liste_libelle_risque))
            .ForMember(d => d.DateDebutProgrammation, s => s.MapFrom(x => x.Date_debut_programmation))
            .ForMember(d => d.DateFinProgrammation, s => s.MapFrom(x => x.Date_fin_programmation))
            .ForMember(d => d.DateDebutEtude, s => s.MapFrom(x => x.Date_debut_etude))
            .ForMember(d => d.DateFinEtude, s => s.MapFrom(x => x.Date_fin_etude))
            .ForMember(d => d.DateDebutInformation, s => s.MapFrom(x => x.Date_debut_information))
            .ForMember(d => d.DateFinInformation, s => s.MapFrom(x => x.Date_fin_information))
            .ForMember(d => d.DateRealisation, s => s.MapFrom(x => x.Date_realisation))
            .ForMember(d => d.DateDiffusion, s => s.MapFrom(x => x.Date_diffusion))
            .ForMember(d => d.DatePublicationWeb, s => s.MapFrom(x => x.Date_publication_web))
            ;

        CreateMap<GeoRisques.RisqueGaspar, LibelleRisque>()
            .ForMember(d => d.NumeroRisque, s => s.MapFrom(x => x.Num_risque))
            .ForMember(d => d.LibelleRisqueLong, s => s.MapFrom(x => x.Libelle_risque_long))
            ;
    }
}
