using AutoMapper;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Domain.Modules.Taches.Entities;

namespace Hkn.Module.Taches.Mappings;
public class TacheProfile : Profile
{
    public TacheProfile()
    {
        _ = CreateMap<TacheEntity, Tache>()
            .ForMember(e => e.Id, o => o.MapFrom(n => n.ApplicationId))
            .ForMember(e => e.ModuleId, o => o.MapFrom(n => n.Id))
            .ForMember(e => e.PersonneAffecteeId, o => o.MapFrom(n => n.PersonneAffecteeId))
            .ForMember(e => e.Titre, o => o.MapFrom(n => n.Titre))
            .ForMember(e => e.Description, o => o.MapFrom(n => n.Description))
            .ForMember(e => e.Statut, o => o.MapFrom(n => n.Statut))
            .ForMember(e => e.Criticite, o => o.MapFrom(n => n.Criticite))
            .ForMember(e => e.Type, o => o.MapFrom(n => n.Type))
            .ForMember(e => e.Categorie, o => o.MapFrom(n => n.Categorie))
            .ForMember(e => e.PublicationDate, o => o.MapFrom(n => n.PublicationDate))
            .ForMember(e => e.AffectationDate, o => o.MapFrom(n => n.AffectationDate))
            .ForMember(e => e.DebutTraitementDate, o => o.MapFrom(n => n.DebutTraitementDate))
            .ForMember(e => e.FinTraitementDate, o => o.MapFrom(n => n.FinTraitementDate));


        _ = CreateMap<Tache, TacheEntity>()
            .ForMember(e => e.ApplicationId, o => o.MapFrom(n => n.Id))
            .ForMember(e => e.Id, o => o.MapFrom(n => n.ModuleId))
             .ForMember(e => e.PersonneAffecteeId, o => o.MapFrom(n => n.PersonneAffecteeId))
            .ForMember(e => e.Titre, o => o.MapFrom(n => n.Titre))
            .ForMember(e => e.Description, o => o.MapFrom(n => n.Description))
            .ForMember(e => e.Statut, o => o.MapFrom(n => n.Statut))
            .ForMember(e => e.Criticite, o => o.MapFrom(n => n.Criticite))
            .ForMember(e => e.Type, o => o.MapFrom(n => n.Type))
            .ForMember(e => e.Categorie, o => o.MapFrom(n => n.Categorie))
            .ForMember(e => e.PublicationDate, o => o.MapFrom(n => n.PublicationDate))
            .ForMember(e => e.AffectationDate, o => o.MapFrom(n => n.AffectationDate))
            .ForMember(e => e.DebutTraitementDate, o => o.MapFrom(n => n.DebutTraitementDate))
            .ForMember(e => e.FinTraitementDate, o => o.MapFrom(n => n.FinTraitementDate))
            .ForMember(e => e.CreationDate, opt => opt.Ignore())
            .ForMember(e => e.ModificationDate, opt => opt.Ignore())
            .ForMember(e => e.SuppressionDate, opt => opt.Ignore())
            .ForMember(e => e.EstSupprime, opt => opt.Ignore())
            .ForMember(e => e.SuppressionToken, opt => opt.Ignore());
    }
}
