using AutoMapper;
using FluentAssertions;
using Hkn.Application.Common.Enums.Siren;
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

// SIREN diffusion partiel : 831048996
// SIREN diffusion totale : 853153062
public class SirenClientTest :
    IClassFixture<LoggerFixture<SirenService>>,
    IClassFixture<MapperFixture<SirenProfile>>,
    IClassFixture<InseeHttpClientFixture>
{
    private readonly ILogger<SirenService> _logger;
    private readonly IMapper _mapper;
    private readonly HttpClient _httpClient;

    private readonly SirenService _sirenService;

    public SirenClientTest(
        LoggerFixture<SirenService> loggerFixture,
        MapperFixture<SirenProfile> mapperFixture,
        InseeHttpClientFixture httpClientFixture)
    {
        _logger = loggerFixture.Logger;
        _mapper = mapperFixture.Mapper;
        _httpClient = httpClientFixture.HttpClient;

        _sirenService = new SirenService(
            _logger,
            _mapper,
            _httpClient
            );
    }

    [Fact(DisplayName = "Appelle GetSirenInformationsAsync avec le siren Hoken, retourne les informations légales de Hoken")]
    public async Task GetSirenInformationsAsync_Query_ReturnsAddresses()
    {
        // Prepare
        // Act
        var informations = await _sirenService.GetSirenInformationsAsync(
            853153062,
            cancellationToken: CancellationToken.None);

        // Assert
        informations.Should()
            .NotBeNull();

        informations.Siren.Should().Be(853153062.ToString());
        informations.DiffusionLegale.Should().Be(StatutDiffusionLegaleEnum.DiffusionTotale);
    }
}
