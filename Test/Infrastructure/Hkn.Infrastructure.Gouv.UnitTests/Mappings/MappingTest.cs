using AutoMapper;
using FluentAssertions;
using Hkn.Application.Common.Enums.Siren;
using Hkn.Application.Common.Models.Adresses;
using Hkn.Application.Common.Models.Sirene;
using Hkn.Infrastructure.Gouv.Models;
using Hkn.Infrastructure.Gouv.Models.Adresse;
using Hkn.Infrastructure.Gouv.Profiles;
using Hkn.Infrastructure.Gouv.UnitTests.Fixtures;
using Hkn.Infrastructure.UnitTests.Common;

namespace Hkn.Infrastructure.Gouv.UnitTests.Mappings
{
    public class MappingTest : 
        IClassFixture<MapperFixture<AdresseProfile>>,
        IClassFixture<MapperFixture<SirenProfile>>
    {
        private readonly IMapper _adresseMapper;
        private readonly IMapper _sirenMapper;

        public MappingTest(
            MapperFixture<AdresseProfile> adresseMapperFixture,
            MapperFixture<SirenProfile> sirenMapperFixture
            )
        {
            _adresseMapper = adresseMapperFixture.Mapper;
            _sirenMapper = sirenMapperFixture.Mapper;
        }

        [Fact(DisplayName = "Mappe une adresse retourné par data.gouv.fr à une adresse du domaine applicatif")]
        public void MapClientFeature_Feature_Adresse()
        {
            // Prepare
            var feature = AddressHttpClientFixture.GetResponseSample().Features.First();

            // Act
            Adresse adresse = _adresseMapper.Map<Adresse>(feature);

            // Assert
            adresse.Should()
                .NotBeNull();

            feature.Properties.HouseNumber.Should().Be(adresse.Numero.ToString());
            feature.Properties.Street.Should().Be(adresse.Rue);
            feature.Properties.City.Should().Be(adresse.Ville);
            feature.Properties.CityCode.Should().Be(adresse.CodeVille.ToString());
            feature.Properties.PostCode.Should().Be(adresse.CodePostal.ToString());
        }

        [Fact(DisplayName = "Mappe des informations retourné par api.insee.fr à des informations légales")]
        public void MapClientResponse_Response_InformationsLegales()
        {
            // Prepare
            var response = InseeHttpClientFixture.GetResponseSample();

            // Act
            InformationsLegales informationsLegales = _sirenMapper.Map<InformationsLegales>(response.UniteLegale);

            // Assert
            informationsLegales.Should()
                .NotBeNull();

            informationsLegales.Siren.Should().Be(response.UniteLegale.Siren);
            informationsLegales.DiffusionLegale.Should().Be(
                StatutDiffusionLegaleEnum.DiffusionTotale);
        }
    }
}
