using AutoMapper;
using FluentAssertions;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Taches.Enums;
using Hkn.Application.Modules.Taches.Features;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Mappings;
using Hkn.Application.Modules.Taches.Models;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace Hkn.Application.UnitTests.Modules.Taches.Features;

[TestFixture]
public class CreerTacheCommandHandlerTests
{
    private Mock<ITachesService> _tachesServiceMock = null!;
    private Mock<ILiensTachesService> _liensTachesServiceMock = null!;
    private Mock<IHokenDbContext> _dbContextMock = null!;
    private IMapper _mapper = null!;
    private IMediator _mediator = null!;

    [SetUp]
    public void Setup()
    {
        // === Mocks des services ===
        _tachesServiceMock = new Mock<ITachesService>();
        _liensTachesServiceMock = new Mock<ILiensTachesService>();
        _dbContextMock = new Mock<IHokenDbContext>();

        _dbContextMock
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // === LoggerFactory requis pour Mediator et AutoMapper ===
        var loggerFactory = LoggerFactory.Create(builder => { /* pas besoin de console en test */ });

        // === AutoMapper configuration ===
        var config = new MapperConfiguration(cfg =>
        {
            // On scanne l’assembly du module Tâches
            cfg.AddMaps(typeof(CreerTacheCommand).Assembly);
            // Et explicitement le profil si tu en as un (à adapter)
            cfg.AddMaps(typeof(TacheProfile).Assembly);
        }, loggerFactory);

        _mapper = config.CreateMapper();

        // === Configuration DI ===
        var services = new ServiceCollection();

        services.AddSingleton(_mapper);
        services.AddSingleton(loggerFactory);

        services.AddSingleton(_tachesServiceMock.Object);
        services.AddSingleton(_liensTachesServiceMock.Object);
        services.AddSingleton(_dbContextMock.Object);

        // Ajout de tous les handlers de l’assembly des Tâches
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreerTacheCommand).Assembly));

        var provider = services.BuildServiceProvider();

        _mediator = provider.GetRequiredService<IMediator>();
    }

    [Test]
    public async Task CreerTacheCommand_Should_Create_Tache()
    {
        // ARRANGE
        var command = new CreerTacheCommand
        {
            Titre = "Tâche test",
            Description = "Description de test",
            Statut = TacheStatut.Brouillon,
            Criticite = TacheCriticite.Normal,
            Type = TacheType.Etude,
            Categorie = TacheCategorie.Production,
            PersonneAffecteeId = null,
            Module = LienTacheModule.ModuleTaches,
            CreateurID = Guid.NewGuid(),
            CoucheMetier = LienTacheCoucheMetier.Dossier, // adapte selon tes enums/règles
            CoucheMetierId = Guid.NewGuid()
        };

        var fakeLienId = Guid.NewGuid();
        var fakeTacheModuleId = Guid.NewGuid();

        _liensTachesServiceMock
            .Setup(x => x.CreateLienTacheAsync(It.IsAny<LienTache>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new LienTache { Id = fakeLienId });

        _tachesServiceMock
            .Setup(x => x.CreateTacheAsync(It.IsAny<Tache>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Tache
            {
                Id = fakeLienId,
                ModuleId = fakeTacheModuleId,
                Titre = "titre",
                Statut = command.Statut
            });

        // ACT
        var result = await _mediator.Send(command);

        // ASSERT
        result.Should().NotBeNull();
        result.Id.Should().Be(fakeLienId);
        result.ModuleId.Should().Be(fakeTacheModuleId);

        _tachesServiceMock.Verify(
            x => x.CreateTacheAsync(It.IsAny<Tache>(), It.IsAny<CancellationToken>()),
            Times.Once);

        _liensTachesServiceMock.Verify(
            x => x.UpdateLienTacheAsync(
                It.Is<LienTache>(l => l.Id == fakeLienId && l.ModuleId == fakeTacheModuleId),
                It.IsAny<CancellationToken>()),
            Times.Once);

        _dbContextMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }
}