using AutoMapper;
using Hkn.Application.CoucheCourtiers.Features.Groupements;
using Hkn.Application.CoucheCourtiers.Models.Groupements;
using Hkn.Domain.Application.CoucheCourtiers.Groupements;

namespace Hkn.Application.CoucheCourtiers.Mappings;
public class GroupementProfile : Profile
{
    public GroupementProfile()
    {
        _ = CreateMap<GroupementEntity, Groupement>()
            .ForMember(e => e.Id, o => o.MapFrom(n => n.Id))
            .ForMember(e => e.Libelle, o => o.MapFrom(n => n.Libelle))
            .ForMember(e => e.CreationDate, o => o.MapFrom(n => n.CreationDate))
            .ForMember(e => e.ModificationDate, o => o.MapFrom(n => n.ModificationDate))
            .ForMember(e => e.EstSupprime, o => o.MapFrom(n => n.EstSupprime))
            .ForMember(e => e.SuppressionDate, o => o.MapFrom(n => n.SuppressionDate))
            .ForMember(e => e.SuppressionToken, o => o.MapFrom(n => n.SuppressionToken))
            .ForMember(e => e.CreationUserId, o => o.MapFrom(n => n.CreationUserId))
            .ForMember(e => e.ModificationUserId, o => o.MapFrom(n => n.ModificationUserId))
            .ForMember(e => e.SuppressionUserId, o => o.MapFrom(n => n.SuppressionUserId));

        _ = CreateMap<Groupement, GroupementEntity>()
            .ForMember(e => e.Id, o => o.MapFrom(n => n.Id))
            .ForMember(e => e.Libelle, o => o.MapFrom(n => n.Libelle))
            .ForMember(e => e.CreationDate, opt => opt.Ignore())
            .ForMember(e => e.ModificationDate, opt => opt.Ignore())
            .ForMember(e => e.EstSupprime, opt => opt.Ignore())
            .ForMember(e => e.SuppressionDate, opt => opt.Ignore())
            .ForMember(e => e.SuppressionToken, opt => opt.Ignore())
            .ForMember(e => e.CreationUserId, opt => opt.Ignore())
            .ForMember(e => e.ModificationUserId, opt => opt.Ignore())
            .ForMember(e => e.SuppressionUserId, opt => opt.Ignore());

        _ = CreateMap<CreerGroupementCommand, Groupement>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ForMember(e => e.Libelle, o => o.MapFrom(n => n.Libelle))
            .ForMember(e => e.CreationDate, opt => opt.Ignore())
            .ForMember(e => e.ModificationDate, opt => opt.Ignore())
            .ForMember(e => e.EstSupprime, opt => opt.Ignore())
            .ForMember(e => e.SuppressionDate, opt => opt.Ignore())
            .ForMember(e => e.SuppressionToken, opt => opt.Ignore());

        _ = CreateMap<GroupementEntity_AgenceEntity, Groupement_Agence>()
            .ForMember(e => e.AgenceId, o => o.MapFrom(n => n.AgenceId))
            .ForMember(e => e.GroupementId, o => o.MapFrom(n => n.GroupementId))
            .ForMember(e => e.Agence, opt => opt.Ignore())
            .ForMember(e => e.Groupement, opt => opt.Ignore());

        _ = CreateMap<Groupement_Agence, GroupementEntity_AgenceEntity>()
            .ForMember(e => e.AgenceId, o => o.MapFrom(n => n.AgenceId))
            .ForMember(e => e.GroupementId, o => o.MapFrom(n => n.GroupementId))
            .ForMember(e => e.Agence, opt => opt.Ignore())
            .ForMember(e => e.Groupement, opt => opt.Ignore());

        _ = CreateMap<CreerGroupement_AgenceCommand, Groupement_Agence>()
            .ForMember(e => e.AgenceId, o => o.MapFrom(n => n.AgenceId))
            .ForMember(e => e.GroupementId, o => o.MapFrom(n => n.GroupementId))
            .ForMember(e => e.Agence, opt => opt.Ignore())
            .ForMember(e => e.Groupement, opt => opt.Ignore());
    }
}
