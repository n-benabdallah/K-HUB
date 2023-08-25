using AutoMapper;
using Hkn.Application.Common.Enums.Siren;
using Hkn.Application.Common.Models.Sirene;
using Hkn.Infrastructure.Gouv.Models.Sirene;

namespace Hkn.Infrastructure.Gouv.Profiles
{
    public class SirenProfile : Profile
    {
        public SirenProfile()
        {
            CreateMap<string, StatutDiffusionLegaleEnum>()
                .ConvertUsing<StatutDiffusionLegaleEnumConverter>();

            CreateMap<UniteLegale, InformationsLegales>()
                .ForMember(dest => dest.Siren, source => source.MapFrom(x => x.Siren))
                .ForMember(dest => dest.DiffusionLegale,
                    source => source.MapFrom(x => x.StatutDiffusionUniteLegale));
        }
    }

    internal class StatutDiffusionLegaleEnumConverter : ITypeConverter<string, StatutDiffusionLegaleEnum>
    {
        public StatutDiffusionLegaleEnum Convert(
            string source,
            StatutDiffusionLegaleEnum destination,
            ResolutionContext context)
        {
            if (source == "O") return StatutDiffusionLegaleEnum.DiffusionTotale;
            else if (source == "P") return StatutDiffusionLegaleEnum.DiffusionPartielle;
            else if (source == "N") return StatutDiffusionLegaleEnum.AucuneDiffusion;
            return StatutDiffusionLegaleEnum.Inconnue;
        }
    }
}
