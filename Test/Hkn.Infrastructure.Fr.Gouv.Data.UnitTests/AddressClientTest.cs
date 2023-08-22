using AutoMapper;
using FluentAssertions;
using Hkn.Infrastructure.Fr.Gouv.Data.UnitTests.Fixtures;
using Hkn.Infrastructure.UnitTests.Common;
using Hkn.UnitTests.Common.Fixtures;
using Microsoft.Extensions.Logging;

namespace Hkn.Infrastructure.Fr.Gouv.Data
{
    public class AddressClientTest : 
        IClassFixture<LoggerFixture<AddressService>>,
        IClassFixture<MapperFixture<AddressProfile>>,
        IClassFixture<HttpClientFixture>
    {
        private readonly ILogger<AddressService> _logger;
        private readonly IMapper _mapper;
        private readonly HttpClient _httpClient;

        private readonly AddressService _addressClient;

        public AddressClientTest(
            LoggerFixture<AddressService> loggerFixture,
            MapperFixture<AddressProfile> mapperFixture,
            HttpClientFixture httpClientFixture)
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

        [Fact]
        public async Task Test1()
        {
            // Prepare
            // Act
            var adresses = await _addressClient.GetAddresses(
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