using AutoMapper;
using Hkn.Application.CoucheCourtiers.Agences.Features;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;

namespace Hkn.Application.CoucheCourtiers.Agences.Mappings;
public class AgenceProfile : Profile
{
    public AgenceProfile()
    {
        _ = CreateMap<Agence, AgenceEntity>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ForMember(e => e.Type, o => o.MapFrom(n => n.Type))
            .ForMember(e => e.RaisonSociale, o => o.MapFrom(n => n.RaisonSociale))
            .ForMember(e => e.NomCommercial, o => o.MapFrom(n => n.NomCommercial))
            .ForMember(e => e.Orias, o => o.MapFrom(n => n.Orias))
            .ForMember(e => e.Siren, o => o.MapFrom(n => n.Siren))
            .ForMember(e => e.CompagnieId, o => o.MapFrom(n => n.CompagnieId))
            .ForMember(e => e.Statut, o => o.MapFrom(n => n.Statut))
            .ForMember(e => e.CapitalSocial, o => o.MapFrom(n => n.CapitalSocial))
            .ForMember(e => e.RCS, o => o.MapFrom(n => n.RCS))
            //.ForMember(e => e.CoordonneesPostalesIds, o => o.MapFrom(n => n.CoordonneesPostalesIds))
            //.ForMember(e => e.CoordonneesBancairesIds, o => o.MapFrom(n => n.CoordonneesBancairesIds))
            //.ForMember(e => e.EmailsIds, o => o.MapFrom(n => n.EmailsIds))
            //.ForMember(e => e.TelephonesIds, o => o.MapFrom(n => n.TelephonesIds))
            //.ForMember(e => e.MomentsClesIds, o => o.MapFrom(n => n.MomentsClesIds))
            .ForMember(e => e.Groupements_AgencesIds, o => o.MapFrom(n => n.Groupements_AgencesIds))
            .ReverseMap();

        _ = CreateMap<CreerAgenceCommand, Agence>()
            .ForMember(e => e.Id, opt => opt.Ignore());

        //_ = CreateMap<CreerCompagnieCommand, AgenceCompagnie>()
        //    .ForMember(e => e.Id, opt => opt.Ignore());

        _ = CreateMap<AjouterAgenceCoordonneesBancairesCommand, AgenceCoordonneesBancaires>()
            .ForMember(e => e.Id, opt => opt.Ignore());

        _ = CreateMap<AjouterAgenceCoordonneesPostalesCommand, AgenceCoordonneesPostales>()
            .ForMember(e => e.Id, opt => opt.Ignore());

        _ = CreateMap<AjouterAgenceEmailCommand, AgenceEmail>()
            .ForMember(e => e.Id, opt => opt.Ignore());

        _ = CreateMap<AjouterAgenceTelephoneCommand, AgenceTelephone>()
            .ForMember(e => e.Id, opt => opt.Ignore());

        _ = CreateMap<AjouterAgenceCompagnieCommand, AgenceCompagnie>()
            .ForMember(e => e.Id, opt => opt.Ignore());

        _ = CreateMap<AjouterAgenceCompagnieCommand, AgenceCompagnie>()
            .ForMember(e => e.Id, opt => opt.Ignore());

        _ = CreateMap<AjouterAgenceMomentCleCommand, AgenceMomentCle>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ReverseMap();

        _ = CreateMap<AgenceCoordonneesBancaires, AgenceCoordonneesBancairesEntity>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ReverseMap();

        _ = CreateMap<AgenceCoordonneesPostales, AgenceCoordonneesPostalesEntity>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ReverseMap();

        _ = CreateMap<AgenceEmail, AgenceEmailEntity>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ReverseMap();

        _ = CreateMap<AgenceTelephone, AgenceTelephoneEntity>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ReverseMap();

        _ = CreateMap<AgenceCompagnie, AgenceCompagnieEntity>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ReverseMap();

        _ = CreateMap<AgenceMomentCle, AgenceMomentCleEntity>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ReverseMap();

        _ = CreateMap<AgenceCompagnie, AgenceCompagnieEntity>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ReverseMap();
    }
}
