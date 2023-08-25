using AutoMapper;
using FluentAssertions;
using Hkn.Infrastructure.Gouv.Profiles;
using Hkn.Infrastructure.Gouv.Services;
using Hkn.Infrastructure.Gouv.UnitTests.Fixtures;
using Hkn.Infrastructure.UnitTests.Common;
using Hkn.UnitTests.Common.Fixtures;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Infrastructure.Gouv.UnitTests;

public class GeoRisquesClientTest :
    IClassFixture<LoggerFixture<GeoRisquesService>>,
    IClassFixture<MapperFixture<AdresseProfile>>,
    IClassFixture<GeoRisquesHttpClientFixture>
{
    private readonly ILogger<GeoRisquesService> _logger;
    private readonly IMapper _mapper;
    private readonly HttpClient _httpClient;

    private readonly GeoRisquesService _geoRisquesService;

    public GeoRisquesClientTest(
        LoggerFixture<GeoRisquesService> loggerFixture,
        MapperFixture<AdresseProfile> mapperFixture,
        GeoRisquesHttpClientFixture httpClientFixture)
    {
        _logger = loggerFixture.Logger;
        _mapper = mapperFixture.Mapper;
        _httpClient = httpClientFixture.HttpClient;

        _geoRisquesService = new GeoRisquesService(
            _logger,
            _mapper,
            _httpClient,
            new GeoRisques.V1Client(_httpClient)
            );
    }

    [Fact(DisplayName = "Appelle GetRisquesSismiquesAsync avec une latlong, retourne les risques sismiques associés")]
    public async Task GetRisquesSismiquesAsync_Query_PaginatedResponseZonageSismique()
    {
        // Prepare
        // Act
        var risques = await _geoRisquesService.GetRisquesSismiquesAsync(
            4.8287033569842714,
            45.75631529193423,
            cancellationToken: CancellationToken.None);

        // Assert
        risques.Should().NotBeNull();

        risques.Data.First().Code_insee.Should()
            .Be(GeoRisquesHttpClientFixture.GetResponseSample().Data.First().CodeInsee);
        risques.Data.First().Libelle_commune.Should()
            .Be(GeoRisquesHttpClientFixture.GetResponseSample().Data.First().LibelleCommune);
        risques.Data.First().Code_zone.Should()
            .Be(GeoRisquesHttpClientFixture.GetResponseSample().Data.First().CodeZone);
        risques.Data.First().Zone_sismicite.Should()
            .Be(GeoRisquesHttpClientFixture.GetResponseSample().Data.First().ZoneSismicite);
    }
}
