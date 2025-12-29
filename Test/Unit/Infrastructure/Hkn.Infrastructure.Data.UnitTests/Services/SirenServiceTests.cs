using AutoMapper;
using FluentAssertions;
using Hkn.Infrastructure.Data.Helpers;
using Hkn.Infrastructure.Data.Siren.Mappings;
using Hkn.Infrastructure.Data.Siren.Models;
using Hkn.Infrastructure.Data.Siren.Services;
using Microsoft.Extensions.Logging;
using Moq;
using Newtonsoft.Json;
using System.Net;
using System.Text;

namespace Hkn.Infrastructure.Data.UnitTests.Siren;

[TestFixture]
public class SirenServiceTests
{
    private Mock<IApiHelper> _apiHelperMock = null!;
    private IMapper _mapper = null!;
    private SirenService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _apiHelperMock = new Mock<IApiHelper>(MockBehavior.Strict);

        var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());
        var cfg = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<SirenProfile>();
        }, loggerFactory);
        _mapper = cfg.CreateMapper();

        var logger = Mock.Of<ILogger<SirenService>>();

        _service = new SirenService(logger, _mapper, _apiHelperMock.Object);
    }

    [TearDown]
    public void TearDown()
    {
        _apiHelperMock.VerifyNoOtherCalls();
    }

    private static HttpResponseMessage JsonResponse(object payload)
    {
        var json = JsonConvert.SerializeObject(payload);
        return new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };
    }

    [Test]
    public async Task GetSocieteAsync_Should_Call_Api_With_Siren_And_Return_Mapped_Societe()
    {
        // Arrange
        var siren = "123456789";

        var root = new SirenRoot
        {
            Results = new List<SirenResult>
            {
                new()
                {
                    Siren = siren,
                    NomComplet = "MA SOCIETE",
                    NombreEtablissements = 3,
                    NombreEtablissementsOuverts = 2
                }
            }
        };

        _apiHelperMock
            .Setup(h => h.GetAsync(It.Is<string>(u => u.Contains("?q=" + siren))))
            .ReturnsAsync(JsonResponse(root));

        // Act
        var result = await _service.GetSocieteAsync(siren);

        // Assert
        result.Should().NotBeNull();
        result!.Siren.Should().Be(siren);
        result.Nom.Should().Be("MA SOCIETE");
        result.NombreEtablissements.Should().Be(3);
        result.NombreEtablissementsOuverts.Should().Be(2);

        _apiHelperMock.Verify(h => h.GetAsync(It.Is<string>(u => u.Contains("?q=" + siren))), Times.Once);
    }

    [Test]
    public async Task GetEtablissementsAsync_Should_Call_Api_Twice_And_Put_Siege_First()
    {
        // Arrange
        var siren = "123456789";

        var firstRoot = new SirenRoot
        {
            Results = new List<SirenResult>
            {
                new()
                {
                    Siren = siren,
                    NomRaisonSociale = "MA SOCIETE",
                    Siege = new SirenSiege
                    {
                        Siret = "12345678900019",
                        EstSiege = true,
                        Commune = "PARIS",
                        CodePostal = "75002"
                    }
                }
            }
        };

        var etab1 = new SirenEtablissement
        {
            Siret = "12345678900019",
            EstSiege = true,
            Commune = "PARIS",
            CodePostal = "75002"
        };

        var etab2 = new SirenEtablissement
        {
            Siret = "12345678900027",
            EstSiege = false,
            Commune = "LYON",
            CodePostal = "69002"
        };

        var secondRoot = new SirenRoot
        {
            Results = new List<SirenResult>
            {
                new()
                {
                    Siren = siren,
                    NomRaisonSociale = "MA SOCIETE",
                    MatchingEtablissements = new List<SirenEtablissement> { etab2, etab1 } // désordre exprès
                }
            }
        };

        _apiHelperMock
            .Setup(h => h.GetAsync(It.Is<string>(u => u.Contains("?q=" + siren))))
            .ReturnsAsync(JsonResponse(firstRoot));

        _apiHelperMock
            .Setup(h => h.GetAsync(It.Is<string>(u => u.Contains("?q=MA SOCIETE"))))
            .ReturnsAsync(JsonResponse(secondRoot));

        // Act
        var result = await _service.GetEtablissementsAsync(siren);

        // Assert
        result.Should().NotBeNull();
        result!.Count.Should().Be(2);
        result[0].EstSiege.Should().BeTrue();
        result[0].Siret.Should().Be("12345678900019");
        result[1].Siret.Should().Be("12345678900027");

        _apiHelperMock.Verify(h => h.GetAsync(It.Is<string>(u => u.Contains("?q=" + siren))), Times.Once);
        _apiHelperMock.Verify(h => h.GetAsync(It.Is<string>(u => u.Contains("?q=MA SOCIETE"))), Times.Once);
    }

    [Test]
    public async Task IsFermeeAsync_Should_Return_True_When_DateFermeture_Is_Not_Null()
    {
        // Arrange
        var siren = "123456789";

        var root = new SirenRoot
        {
            Results = new List<SirenResult>
            {
                new()
                {
                    Siren = siren,
                    DateFermeture = new DateTime(2024, 1, 1)
                }
            }
        };

        _apiHelperMock
            .Setup(h => h.GetAsync(It.Is<string>(u => u.Contains("?q=" + siren))))
            .ReturnsAsync(JsonResponse(root));

        // Act
        var result = await _service.IsFermeeAsync(siren);

        // Assert
        result.Should().BeTrue();

        _apiHelperMock.Verify(h => h.GetAsync(It.Is<string>(u => u.Contains("?q=" + siren))), Times.Once);
    }
}