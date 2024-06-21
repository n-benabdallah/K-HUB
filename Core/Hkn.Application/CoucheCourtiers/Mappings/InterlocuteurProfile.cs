using AutoMapper;
using Hkn.Application.CoucheCourtiers.Features.Agences;
using Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Hkn.Domain.Application.CoucheCourtiers.Interlocuteurs.Entities;

namespace Hkn.Application.CoucheCourtiers.Mappings;
public class InterlocuteurProfile : Profile
{
    public InterlocuteurProfile()
    {
        _ = CreateMap<InterlocuteurEntity, Interlocuteur>()
            .ForMember(e => e.Id, o => o.MapFrom(n => n.Id))
            .ForMember(e => e.AgenceId, o => o.MapFrom(n => n.AgenceId))
            .ForMember(e => e.Nom, o => o.MapFrom(n => n.Nom))
            .ForMember(e => e.Prenom, o => o.MapFrom(n => n.Prenom))
            .ForMember(e => e.Civilite, o => o.MapFrom(n => n.Civilite))
            .ForMember(e => e.Role, o => o.MapFrom(n => n.Role))
            .ForMember(e => e.Statut, o => o.MapFrom(n => n.Statut))
            .ForMember(e => e.Emails, o => o.MapFrom(n => n.Emails))
            .ForMember(e => e.CoordonneesPostales, o => o.MapFrom(n => n.CoordonneesPostales))
            .ForMember(e => e.Telephones, o => o.MapFrom(n => n.Telephones))
            .ForMember(e => e.CreationDate, o => o.MapFrom(n => n.CreationDate))
            .ForMember(e => e.ModificationDate, o => o.MapFrom(n => n.ModificationDate))
            .ForMember(e => e.EstSupprime, o => o.MapFrom(n => n.EstSupprime))
            .ForMember(e => e.SuppressionDate, o => o.MapFrom(n => n.SuppressionDate))
            .ForMember(e => e.SuppressionToken, o => o.MapFrom(n => n.SuppressionToken))
            .ForMember(e => e.CreationUserId, o => o.MapFrom(n => n.CreationUserId))
            .ForMember(e => e.ModificationUserId, o => o.MapFrom(n => n.ModificationUserId))
            .ForMember(e => e.SuppressionUserId, o => o.MapFrom(n => n.SuppressionUserId));

        _ = CreateMap<Interlocuteur, InterlocuteurEntity>()
            .ForMember(e => e.Id, o => o.MapFrom(n => n.Id))
            .ForMember(e => e.AgenceId, o => o.MapFrom(n => n.AgenceId))
            .ForMember(e => e.Nom, o => o.MapFrom(n => n.Nom))
            .ForMember(e => e.Prenom, o => o.MapFrom(n => n.Prenom))
            .ForMember(e => e.Civilite, o => o.MapFrom(n => n.Civilite))
            .ForMember(e => e.Role, o => o.MapFrom(n => n.Role))
            .ForMember(e => e.Statut, o => o.MapFrom(n => n.Statut))
            .ForMember(e => e.Emails, o => o.Ignore())
            .ForMember(e => e.CoordonneesPostales, o => o.Ignore())
            .ForMember(e => e.Telephones, o => o.Ignore())
            .ForMember(e => e.CreationDate, o => o.Ignore())
            .ForMember(e => e.ModificationDate, o => o.Ignore())
            .ForMember(e => e.EstSupprime, o => o.Ignore())
            .ForMember(e => e.SuppressionDate, o => o.Ignore())
            .ForMember(e => e.SuppressionToken, o => o.Ignore())
            .ForMember(e => e.CreationUserId, o => o.Ignore())
            .ForMember(e => e.ModificationUserId, o => o.Ignore())
            .ForMember(e => e.SuppressionUserId, o => o.Ignore());

        _ = CreateMap<InterlocuteurEmailEntity, InterlocuteurEmail>()
            .ForMember(e => e.Id, o => o.MapFrom(n => n.Id))
            .ForMember(e => e.InterlocuteurId, o => o.MapFrom(n => n.InterlocuteurId))
            .ForMember(e => e.Libelle, o => o.MapFrom(n => n.Libelle))
            .ForMember(e => e.AdresseMail, o => o.MapFrom(n => n.AdresseMail))
            .ForMember(e => e.Fonction, o => o.MapFrom(n => n.Fonction))
            .ForMember(e => e.Interlocuteur, o => o.MapFrom(n => n.Interlocuteur))
            .ForMember(e => e.CreationDate, o => o.MapFrom(n => n.CreationDate))
            .ForMember(e => e.ModificationDate, o => o.MapFrom(n => n.ModificationDate))
            .ForMember(e => e.EstSupprime, o => o.MapFrom(n => n.EstSupprime))
            .ForMember(e => e.SuppressionDate, o => o.MapFrom(n => n.SuppressionDate))
            .ForMember(e => e.SuppressionToken, o => o.MapFrom(n => n.SuppressionToken));

        _ = CreateMap<InterlocuteurEmail, InterlocuteurEmailEntity>()
            .ForMember(e => e.Id, o => o.MapFrom(n => n.Id))
            .ForMember(e => e.InterlocuteurId, o => o.MapFrom(n => n.InterlocuteurId))
            .ForMember(e => e.Libelle, o => o.MapFrom(n => n.Libelle))
            .ForMember(e => e.AdresseMail, o => o.MapFrom(n => n.AdresseMail))
            .ForMember(e => e.Fonction, o => o.MapFrom(n => n.Fonction))
            .ForMember(e => e.Interlocuteur, opt => opt.Ignore())
            .ForMember(e => e.CreationDate, opt => opt.Ignore())
            .ForMember(e => e.ModificationDate, opt => opt.Ignore())
            .ForMember(e => e.EstSupprime, opt => opt.Ignore())
            .ForMember(e => e.SuppressionDate, opt => opt.Ignore())
            .ForMember(e => e.SuppressionToken, opt => opt.Ignore())
            .ForMember(e => e.CreationUserId, opt => opt.Ignore())
            .ForMember(e => e.ModificationUserId, opt => opt.Ignore())
            .ForMember(e => e.SuppressionUserId, opt => opt.Ignore());

        _ = CreateMap<InterlocuteurTelephoneEntity, InterlocuteurTelephone>()
            .ForMember(e => e.Id, o => o.MapFrom(n => n.Id))
            .ForMember(e => e.InterlocuteurId, o => o.MapFrom(n => n.InterlocuteurId))
            .ForMember(e => e.Libelle, o => o.MapFrom(n => n.Libelle))
            .ForMember(e => e.NumeroTelephone, o => o.MapFrom(n => n.NumeroTelephone))
            .ForMember(e => e.Fonction, o => o.MapFrom(n => n.Fonction))
            .ForMember(e => e.Interlocuteur, o => o.MapFrom(n => n.Interlocuteur))
            .ForMember(e => e.CreationDate, o => o.MapFrom(n => n.CreationDate))
            .ForMember(e => e.ModificationDate, o => o.MapFrom(n => n.ModificationDate))
            .ForMember(e => e.EstSupprime, o => o.MapFrom(n => n.EstSupprime))
            .ForMember(e => e.SuppressionDate, o => o.MapFrom(n => n.SuppressionDate))
            .ForMember(e => e.SuppressionToken, o => o.MapFrom(n => n.SuppressionToken));

        _ = CreateMap<InterlocuteurTelephone, InterlocuteurTelephoneEntity>()
            .ForMember(e => e.Id, o => o.MapFrom(n => n.Id))
            .ForMember(e => e.InterlocuteurId, o => o.MapFrom(n => n.InterlocuteurId))
            .ForMember(e => e.Libelle, o => o.MapFrom(n => n.Libelle))
            .ForMember(e => e.NumeroTelephone, o => o.MapFrom(n => n.NumeroTelephone))
            .ForMember(e => e.Fonction, o => o.MapFrom(n => n.Fonction))
            .ForMember(e => e.Interlocuteur, opt => opt.Ignore())
            .ForMember(e => e.CreationDate, opt => opt.Ignore())
            .ForMember(e => e.ModificationDate, opt => opt.Ignore())
            .ForMember(e => e.EstSupprime, opt => opt.Ignore())
            .ForMember(e => e.SuppressionDate, opt => opt.Ignore())
            .ForMember(e => e.SuppressionToken, opt => opt.Ignore())
            .ForMember(e => e.CreationUserId, opt => opt.Ignore())
            .ForMember(e => e.ModificationUserId, opt => opt.Ignore())
            .ForMember(e => e.SuppressionUserId, opt => opt.Ignore());

        _ = CreateMap<CreerInterlocuteurCommand, Interlocuteur>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ForMember(e => e.AgenceId, o => o.MapFrom(n => n.AgenceId))
            .ForMember(e => e.Nom, o => o.MapFrom(n => n.Nom))
            .ForMember(e => e.Prenom, o => o.MapFrom(n => n.Prenom))
            .ForMember(e => e.Civilite, o => o.MapFrom(n => n.Civilite))
            .ForMember(e => e.Role, o => o.MapFrom(n => n.Role))
            .ForMember(e => e.Statut, o => o.MapFrom(n => n.Statut))
            .ForMember(e => e.Emails, opt => opt.Ignore())
            .ForMember(e => e.CoordonneesPostales, opt => opt.Ignore())
            .ForMember(e => e.Telephones, opt => opt.Ignore())
            .ForMember(e => e.CreationDate, opt => opt.Ignore())
            .ForMember(e => e.ModificationDate, opt => opt.Ignore())
            .ForMember(e => e.EstSupprime, opt => opt.Ignore())
            .ForMember(e => e.SuppressionDate, opt => opt.Ignore())
            .ForMember(e => e.SuppressionToken, opt => opt.Ignore())
            .ForMember(e => e.CreationUserId, opt => opt.Ignore())
            .ForMember(e => e.ModificationUserId, opt => opt.Ignore())
            .ForMember(e => e.SuppressionUserId, opt => opt.Ignore());

        _ = CreateMap<AjouterInterlocuteurEmailCommand, InterlocuteurEmail>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ForMember(e => e.InterlocuteurId, o => o.MapFrom(n => n.InterlocuteurId))
            .ForMember(e => e.Libelle, o => o.MapFrom(n => n.Libelle))
            .ForMember(e => e.AdresseMail, o => o.MapFrom(n => n.AdresseMail))
            .ForMember(e => e.Fonction, o => o.MapFrom(n => n.Fonction))
            .ForMember(e => e.Interlocuteur, opt => opt.Ignore())
            .ForMember(e => e.CreationDate, opt => opt.Ignore())
            .ForMember(e => e.ModificationDate, opt => opt.Ignore())
            .ForMember(e => e.EstSupprime, opt => opt.Ignore())
            .ForMember(e => e.SuppressionDate, opt => opt.Ignore())
            .ForMember(e => e.SuppressionToken, opt => opt.Ignore());

        _ = CreateMap<AjouterInterlocuteurTelephoneCommand, InterlocuteurTelephone>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ForMember(e => e.InterlocuteurId, o => o.MapFrom(n => n.InterlocuteurId))
            .ForMember(e => e.Libelle, o => o.MapFrom(n => n.Libelle))
            .ForMember(e => e.NumeroTelephone, o => o.MapFrom(n => n.NumeroTelephone))
            .ForMember(e => e.Fonction, o => o.MapFrom(n => n.Fonction))
            .ForMember(e => e.Interlocuteur, opt => opt.Ignore())
            .ForMember(e => e.CreationDate, opt => opt.Ignore())
            .ForMember(e => e.ModificationDate, opt => opt.Ignore())
            .ForMember(e => e.EstSupprime, opt => opt.Ignore())
            .ForMember(e => e.SuppressionDate, opt => opt.Ignore())
            .ForMember(e => e.SuppressionToken, opt => opt.Ignore());
    }
}
