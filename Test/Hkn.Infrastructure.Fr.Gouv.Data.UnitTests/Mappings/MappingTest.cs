using AutoMapper;
using FluentAssertions;
using Hkn.Application.Common.Models.Adresses;
using Hkn.Infrastructure.Fr.Gouv.Data.Models;
using Hkn.Infrastructure.UnitTests.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Infrastructure.Fr.Gouv.Data.UnitTests.Mappings
{
    public class MappingTest : IClassFixture<MapperFixture<AddressProfile>>
    {
        private readonly IMapper _mapper;

        public MappingTest(MapperFixture<AddressProfile> mapperFixture)
        {
            _mapper = mapperFixture.Mapper;
        }

        [Fact(DisplayName = "Mappe une adresse retourné par data.gouv.fr à une adresse du domaine applicatif")]
        public void MapClientFeature_Feature_Adresse()
        {
            // Prepare
            var feature = new Feature
            {
                Type = "Feature",
                Geometry = new Geometry
                {
                    Type = "Point",
                    Coordinates = new double[] { 4.828632, 45.756189 }
                },
                Properties = new Properties
                {
                    Label = "17 Rue Sala 69002 Lyon",
                    Score = 0.9682054545454545,
                    HouseNumber = "17",
                    Id = "69382_6655_00017",
                    Name = "17 Rue Sala",
                    PostCode = "69002",
                    CityCode = "69382",
                    X = 842137.53,
                    Y = 6519044.44,
                    City = "Lyon",
                    District = "Lyon 2e Arrondissement",
                    Context = "69, Rhône, Auvergne-Rhône-Alpes",
                    Type = "housenumber",
                    Importance = 0.65026,
                    Street = "Rue Sala"
                }
            };

            // Act
            Adresse adresse = _mapper.Map<Adresse>(feature);

            // Assert
            adresse.Should()
                .NotBeNull();

            feature.Properties.HouseNumber.Should().Be(adresse.Numero.ToString());
            feature.Properties.Street.Should().Be(adresse.Rue);
            feature.Properties.City.Should().Be(adresse.Ville);
            feature.Properties.CityCode.Should().Be(adresse.CodeVille.ToString());
            feature.Properties.PostCode.Should().Be(adresse.CodePostal.ToString());
        }
    }
}
