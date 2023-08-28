using AutoMapper;
using FluentAssertions;
using Hkn.Infrastructure.Gouv.Profiles;
using Hkn.Infrastructure.Gouv.Services;
using Hkn.Infrastructure.Gouv.UnitTests.Fixtures;
using Hkn.Infrastructure.UnitTests.Common;
using Hkn.UnitTests.Common.Fixtures;
using Microsoft.Extensions.Logging;

namespace Hkn.Infrastructure.Gouv.UnitTests
{
    public class AdresseClientTest :
        IClassFixture<LoggerFixture<AddressService>>,
        IClassFixture<MapperFixture<AdresseProfile>>,
        IClassFixture<AddressHttpClientFixture>
    {
        private readonly ILogger<AddressService> _logger;
        private readonly IMapper _mapper;
        private readonly HttpClient _httpClient;

        private readonly AddressService _addressClient;

        public AdresseClientTest(
            LoggerFixture<AddressService> loggerFixture,
            MapperFixture<AdresseProfile> mapperFixture,
            AddressHttpClientFixture httpClientFixture)
        {
            _logger = loggerFixture.Logger;
            _mapper = mapperFixture.Mapper;
            _httpClient = httpClientFixture.HttpClient;

            _addressClient = new AddressService(
                _logger,
                _mapper,
                _httpClient
                );
        }

        [Fact(DisplayName = "Appelle GetAddressesAsync avec une adresse, retourne les adresses qui correspondent")]
        public async Task GetAddresses_Query_ReturnsAddresses()
        {
            // Prepare
            // Act
            var adresses = await _addressClient.GetAddressesAsync(
                "17 rue sala",
                limit: 15,
                cancellationToken: CancellationToken.None);

            // Assert
            adresses.Should()
                .NotBeNullOrEmpty();

            adresses.First().Numero.Should().Be(17);
            adresses.First().Rue.Should().Be("Rue Sala");
            adresses.First().Ville.Should().Be("Lyon");
            adresses.First().CodeVille.Should().Be(69382);
            adresses.First().CodePostal.Should().Be(69002);
        }
    }
}