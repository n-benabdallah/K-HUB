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
            .ForMember(e => e.Statut, o => o.MapFrom(n => n.Statut))
            .ForMember(e => e.CapitalSocial, o => o.MapFrom(n => n.CapitalSocial))
            .ForMember(e => e.RCS, o => o.MapFrom(n => n.RCS))
            .ForMember(e => e.CompagnieId, o => o.MapFrom(n => n.CompagnieId))
            .ForMember(e => e.Groupements_AgencesIds, o => o.MapFrom(n => n.Groupements_AgencesIds))
            .ForMember(e => e.Compagnie, o => o.MapFrom(n => n.Compagnie))
            .ForMember(e => e.Emails, o => o.MapFrom(n => n.Emails))
            .ForMember(e => e.CoordonneesPostales, o => o.MapFrom(n => n.CoordonneesPostales))
            .ForMember(e => e.CoordonneesBancaires, o => o.MapFrom(n => n.CoordonneesBancaires))
            .ForMember(e => e.Telephones, o => o.MapFrom(n => n.Telephones))
            .ForMember(e => e.MomentsCles, o => o.MapFrom(n => n.MomentsCles))
            .ReverseMap();

        _ = CreateMap<CreerAgenceCommand, Agence>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ForMember(e => e.Type, o => o.MapFrom(n => n.Type))
            .ForMember(e => e.RaisonSociale, o => o.MapFrom(n => n.RaisonSociale))
            .ForMember(e => e.NomCommercial, o => o.MapFrom(n => n.NomCommercial))
            .ForMember(e => e.Orias, o => o.MapFrom(n => n.Orias))
            .ForMember(e => e.Siren, o => o.MapFrom(n => n.Siren))
            .ForMember(e => e.Statut, o => o.MapFrom(n => n.Statut))
            .ForMember(e => e.CapitalSocial, o => o.MapFrom(n => n.CapitalSocial))
            .ForMember(e => e.RCS, o => o.MapFrom(n => n.RCS))
            .ForMember(e => e.CompagnieId, opt => opt.Ignore())
            .ForMember(e => e.Compagnie, opt => opt.Ignore())
            .ForMember(e => e.Emails, opt => opt.Ignore())
            .ForMember(e => e.CoordonneesPostales, opt => opt.Ignore())
            .ForMember(e => e.CoordonneesBancaires, opt => opt.Ignore())
            .ForMember(e => e.Telephones, opt => opt.Ignore())
            .ForMember(e => e.MomentsCles, opt => opt.Ignore())
            .ForMember(e => e.Groupements_AgencesIds, opt => opt.Ignore());

        _ = CreateMap<AjouterAgenceCoordonneesBancairesCommand, AgenceCoordonneesBancaires>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ForMember(e => e.AgenceId, o => o.MapFrom(n => n.AgenceId))
            .ForMember(e => e.Type, o => o.MapFrom(n => n.Type))
            .ForMember(e => e.Titulaire, o => o.MapFrom(n => n.Titulaire))
            .ForMember(e => e.Domiciliation, o => o.MapFrom(n => n.Domiciliation))
            .ForMember(e => e.Iban, o => o.MapFrom(n => n.Iban))
            .ForMember(e => e.Bic, o => o.MapFrom(n => n.Bic))
            .ForMember(e => e.Agence, opt => opt.Ignore());

        _ = CreateMap<AjouterAgenceCoordonneesPostalesCommand, AgenceCoordonneesPostales>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ForMember(e => e.AgenceId, o => o.MapFrom(n => n.AgenceId))
            .ForMember(e => e.Type, o => o.MapFrom(n => n.Type))
            .ForMember(e => e.NumeroVoie, o => o.MapFrom(n => n.NumeroVoie))
            .ForMember(e => e.Bis, o => o.MapFrom(n => n.Bis))
            .ForMember(e => e.TypeVoie, o => o.MapFrom(n => n.TypeVoie))
            .ForMember(e => e.LibelleVoie, o => o.MapFrom(n => n.LibelleVoie))
            .ForMember(e => e.ComplementAdresse, o => o.MapFrom(n => n.ComplementAdresse))
            .ForMember(e => e.CodeCommune, o => o.MapFrom(n => n.CodeCommune))
            .ForMember(e => e.CodePostal, o => o.MapFrom(n => n.CodePostal))
            .ForMember(e => e.LibelleCommune, o => o.MapFrom(n => n.LibelleCommune))
            .ForMember(e => e.Cedex, o => o.MapFrom(n => n.Cedex))
            .ForMember(e => e.CodePaysEtranger, o => o.MapFrom(n => n.CodePaysEtranger))
            .ForMember(e => e.Adresse, o => o.MapFrom(n => n.Adresse))
            .ForMember(e => e.Latitude, o => o.MapFrom(n => n.Latitude))
            .ForMember(e => e.Longitude, o => o.MapFrom(n => n.Longitude))
            .ForMember(e => e.Agence, opt => opt.Ignore());

        _ = CreateMap<AjouterAgenceEmailCommand, AgenceEmail>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ForMember(e => e.AgenceId, o => o.MapFrom(n => n.AgenceId))
            .ForMember(e => e.Libelle, o => o.MapFrom(n => n.Libelle))
            .ForMember(e => e.AdresseMail, o => o.MapFrom(n => n.AdresseMail))
            .ForMember(e => e.Fonction, o => o.MapFrom(n => n.Fonction))
            .ForMember(e => e.Agence, opt => opt.Ignore());

        _ = CreateMap<AjouterAgenceTelephoneCommand, AgenceTelephone>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ForMember(e => e.AgenceId, o => o.MapFrom(n => n.AgenceId))
            .ForMember(e => e.Libelle, o => o.MapFrom(n => n.Libelle))
            .ForMember(e => e.NumeroTelephone, o => o.MapFrom(n => n.NumeroTelephone))
            .ForMember(e => e.Fonction, o => o.MapFrom(n => n.Fonction))
            .ForMember(e => e.Agence, opt => opt.Ignore());

        _ = CreateMap<AjouterAgenceCompagnieCommand, AgenceCompagnie>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ForMember(e => e.Libelle, o => o.MapFrom(n => n.Libelle))
            .ForMember(e => e.Agences, opt => opt.Ignore());

        _ = CreateMap<AjouterAgenceMomentCleCommand, AgenceMomentCle>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ForMember(e => e.AgenceId, o => o.MapFrom(n => n.AgenceId))
            .ForMember(e => e.Moment, o => o.MapFrom(n => n.Moment))
            .ForMember(e => e.Date, o => o.MapFrom(n => n.Date))
            .ForMember(e => e.Agence, opt => opt.Ignore());

        _ = CreateMap<AgenceCoordonneesBancaires, AgenceCoordonneesBancairesEntity>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ForMember(e => e.AgenceId, o => o.MapFrom(n => n.AgenceId))
            .ForMember(e => e.Type, o => o.MapFrom(n => n.Type))
            .ForMember(e => e.Titulaire, o => o.MapFrom(n => n.Titulaire))
            .ForMember(e => e.Domiciliation, o => o.MapFrom(n => n.Domiciliation))
            .ForMember(e => e.Iban, o => o.MapFrom(n => n.Iban))
            .ForMember(e => e.Bic, o => o.MapFrom(n => n.Bic))
            .ForMember(e => e.Agence, opt => opt.Ignore())
            .ReverseMap();

        _ = CreateMap<AgenceCoordonneesPostales, AgenceCoordonneesPostalesEntity>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ForMember(e => e.AgenceId, o => o.MapFrom(n => n.AgenceId))
            .ForMember(e => e.Type, o => o.MapFrom(n => n.Type))
            .ForMember(e => e.NumeroVoie, o => o.MapFrom(n => n.NumeroVoie))
            .ForMember(e => e.Bis, o => o.MapFrom(n => n.Bis))
            .ForMember(e => e.TypeVoie, o => o.MapFrom(n => n.TypeVoie))
            .ForMember(e => e.LibelleVoie, o => o.MapFrom(n => n.LibelleVoie))
            .ForMember(e => e.ComplementAdresse, o => o.MapFrom(n => n.ComplementAdresse))
            .ForMember(e => e.CodeCommune, o => o.MapFrom(n => n.CodeCommune))
            .ForMember(e => e.CodePostal, o => o.MapFrom(n => n.CodePostal))
            .ForMember(e => e.LibelleCommune, o => o.MapFrom(n => n.LibelleCommune))
            .ForMember(e => e.Cedex, o => o.MapFrom(n => n.Cedex))
            .ForMember(e => e.CodePaysEtranger, o => o.MapFrom(n => n.CodePaysEtranger))
            .ForMember(e => e.Adresse, o => o.MapFrom(n => n.Adresse))
            .ForMember(e => e.Latitude, o => o.MapFrom(n => n.Latitude))
            .ForMember(e => e.Longitude, o => o.MapFrom(n => n.Longitude))
            .ForMember(e => e.Agence, opt => opt.Ignore())
            .ReverseMap();

        _ = CreateMap<AgenceEmail, AgenceEmailEntity>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ForMember(e => e.AgenceId, o => o.MapFrom(n => n.AgenceId))
            .ForMember(e => e.Libelle, o => o.MapFrom(n => n.Libelle))
            .ForMember(e => e.AdresseMail, o => o.MapFrom(n => n.AdresseMail))
            .ForMember(e => e.Fonction, o => o.MapFrom(n => n.Fonction))
            .ForMember(e => e.Agence, opt => opt.Ignore())
            .ReverseMap();

        _ = CreateMap<AgenceTelephone, AgenceTelephoneEntity>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ForMember(e => e.AgenceId, o => o.MapFrom(n => n.AgenceId))
            .ForMember(e => e.Libelle, o => o.MapFrom(n => n.Libelle))
            .ForMember(e => e.NumeroTelephone, o => o.MapFrom(n => n.NumeroTelephone))
            .ForMember(e => e.Fonction, o => o.MapFrom(n => n.Fonction))
            .ForMember(e => e.Agence, opt => opt.Ignore())
            .ReverseMap();

        _ = CreateMap<AgenceCompagnie, AgenceCompagnieEntity>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ForMember(e => e.Libelle, o => o.MapFrom(n => n.Libelle))
            .ForMember(e => e.Agences, opt => opt.Ignore())
            .ReverseMap();

        _ = CreateMap<AgenceMomentCle, AgenceMomentCleEntity>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ForMember(e => e.AgenceId, o => o.MapFrom(n => n.AgenceId))
            .ForMember(e => e.Moment, o => o.MapFrom(n => n.Moment))
            .ForMember(e => e.Date, o => o.MapFrom(n => n.Date))
            .ForMember(e => e.Agence, opt => opt.Ignore())
            .ReverseMap();
    }
}
