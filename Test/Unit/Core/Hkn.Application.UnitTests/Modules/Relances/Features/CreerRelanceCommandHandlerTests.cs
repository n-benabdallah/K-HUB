using AutoMapper;
using FluentAssertions;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Relances.Enums;
using Hkn.Application.Modules.Relances.Features;
using Hkn.Application.Modules.Relances.Interfaces;
using Hkn.Application.Modules.Relances.Models;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace Hkn.Application.UnitTests.Modules.Relances.Features;

[TestFixture]
public class CreerRelanceCommandHandlerTests
{
    private Mock<IRelancesService> _relancesServiceMock = null!;
    private Mock<ILiensRelancesService> _liensRelancesServiceMock = null!;
    private Mock<IHokenDbContext> _dbContextMock = null!;
    private IMapper _mapper = null!;
    private IMediator _mediator = null!;

    [SetUp]
    public void Setup()
    {
        // === Mocks des services ===
        _relancesServiceMock = new Mock<IRelancesService>();
        _liensRelancesServiceMock = new Mock<ILiensRelancesService>();
        _dbContextMock = new Mock<IHokenDbContext>();

        _dbContextMock
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // === LoggerFactory requis pour Mediator et AutoMapper ===
        var loggerFactory = LoggerFactory.Create(builder => { /* pas besoin de console en test */ });

        // === AutoMapper configuration ===
        var config = new MapperConfiguration(cfg =>
        {
            // On scanne l’assembly du module Relances (features, mappings applicatives, etc.)
            cfg.AddMaps(typeof(CreerRelanceCommand).Assembly);
        }, loggerFactory);

        _mapper = config.CreateMapper();

        // === Configuration DI ===
        var services = new ServiceCollection();

        services.AddSingleton(_mapper);
        services.AddSingleton(loggerFactory);

        services.AddSingleton(_relancesServiceMock.Object);
        services.AddSingleton(_liensRelancesServiceMock.Object);
        services.AddSingleton(_dbContextMock.Object);

        // Ajout de tous les handlers de l’assembly des Relances
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreerRelanceCommand).Assembly));

        var provider = services.BuildServiceProvider();

        _mediator = provider.GetRequiredService<IMediator>();
    }

    [Test]
    public async Task CreerRelanceCommand_Should_Create_Relance()
    {
        // ARRANGE
        var command = new CreerRelanceCommand
        {
            Statut = RelanceStatut.Cree,
            Type = RelanceType.DemandeRIB,            // adapte en fonction de tes enums réelles
            Frequence = RelanceFrequence.UniqueImmediat,
            Methode = RelanceMethode.Mail,           // idem
            DebutDate = DateTimeOffset.UtcNow.AddDays(1),
            FinDate = DateTimeOffset.UtcNow.AddDays(10),

            CoucheMetier = LienRelanceCoucheMetier.Dossier,  // selon tes enums
            CoucheMetierId = Guid.NewGuid(),
            Module = LienRelanceModule.ModuleRelances
        };

        var fakeLienId = Guid.NewGuid();
        var fakeRelanceModuleId = Guid.NewGuid();

        _liensRelancesServiceMock
            .Setup(x => x.CreateLienRelanceAsync(It.IsAny<LienRelance>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new LienRelance
            {
                Id = fakeLienId
            });

        _relancesServiceMock
            .Setup(x => x.CreateRelanceAsync(It.IsAny<Relance>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Relance
            {
                Id = fakeLienId,
                ModuleId = fakeRelanceModuleId,
                Statut = command.Statut,
                Frequence = command.Frequence,
                Methode = command.Methode,
                DebutDate = command.DebutDate,
                FinDate = command.FinDate
            });

        _liensRelancesServiceMock
            .Setup(x => x.UpdateLienRelanceAsync(It.IsAny<LienRelance>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((LienRelance l, CancellationToken _) => l);

        // ACT
        var result = await _mediator.Send(command);

        // ASSERT
        result.Should().NotBeNull();
        result.Id.Should().Be(fakeLienId);
        result.ModuleId.Should().Be(fakeRelanceModuleId);
        result.Statut.Should().Be(command.Statut);
        result.Frequence.Should().Be(command.Frequence);
        result.Methode.Should().Be(command.Methode);
        result.DebutDate.Should().Be(command.DebutDate);
        result.FinDate.Should().Be(command.FinDate);

        _liensRelancesServiceMock.Verify(
            x => x.CreateLienRelanceAsync(
                It.Is<LienRelance>(l =>
                    l.CoucheMetierId == command.CoucheMetierId &&
                    l.Module == command.Module &&
                    l.CoucheMetier == command.CoucheMetier),
                It.IsAny<CancellationToken>()),
            Times.Once);

        _relancesServiceMock.Verify(
            x => x.CreateRelanceAsync(
                It.Is<Relance>(r => r.Id == fakeLienId),
                It.IsAny<CancellationToken>()),
            Times.Once);

        _liensRelancesServiceMock.Verify(
            x => x.UpdateLienRelanceAsync(
                It.Is<LienRelance>(l => l.Id == fakeLienId && l.ModuleId == fakeRelanceModuleId),
                It.IsAny<CancellationToken>()),
            Times.Once);

        _dbContextMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }
}