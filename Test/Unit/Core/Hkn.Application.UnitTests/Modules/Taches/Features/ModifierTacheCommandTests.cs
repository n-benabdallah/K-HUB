using AutoMapper;
using FluentAssertions;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Taches.Enums;
using Hkn.Application.Modules.Taches.Features;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace Hkn.Application.UnitTests.Modules.Taches.Features;

[TestFixture]
public class ModifierTacheCommandTests
{
    private Mock<ITachesService> _tachesServiceMock = null!;
    private Mock<ILiensTachesService> _liensTachesServiceMock = null!;
    private Mock<IHokenDbContext> _dbContextMock = null!;
    private IMapper _mapper = null!;
    private IMediator _mediator = null!;

    [SetUp]
    public void Setup()
    {
        _tachesServiceMock = new Mock<ITachesService>();
        _liensTachesServiceMock = new Mock<ILiensTachesService>();
        _dbContextMock = new Mock<IHokenDbContext>();

        _dbContextMock
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // LoggerFactory (même pattern que pour les notes)
        var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());

        // AutoMapper – on scanne l’assembly des Tâches (même si ModifierTache ne l’utilise pas directement)
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddMaps(typeof(ModifierTacheCommand).Assembly);
        }, loggerFactory);

        _mapper = config.CreateMapper();

        var services = new ServiceCollection();

        services.AddSingleton(_mapper);
        services.AddSingleton(loggerFactory);
        services.AddSingleton(_tachesServiceMock.Object);
        services.AddSingleton(_liensTachesServiceMock.Object);
        services.AddSingleton(_dbContextMock.Object);

        // Enregistre tous les handlers de l’assembly Tâches
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(ModifierTacheCommand).Assembly));

        var provider = services.BuildServiceProvider();
        _mediator = provider.GetRequiredService<IMediator>();
    }

    [Test]
    public async Task ModifierTache_Should_Update_Tache()
    {
        // Arrange
        var tacheId = Guid.NewGuid();
        var moduleId = Guid.NewGuid();

        var tache = new Tache
        {
            Id = tacheId,
            ModuleId = moduleId,
            Titre = "Tâche mise à jour",
            Description = "Description mise à jour",
            Statut = TacheStatut.Brouillon,
            Criticite = TacheCriticite.Normal,
            Type = TacheType.Etude,
            Categorie = TacheCategorie.Production
        };

        var command = new ModifierTacheCommand { Tache = tache };

        _liensTachesServiceMock
            .Setup(x => x.GetLienTacheByIdAsync(tache.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new LienTache { Id = tacheId, ModuleId = moduleId });

        _tachesServiceMock
            .Setup(x => x.UpdateTacheAsync(It.IsAny<Tache>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(tache);

        // Act
        var result = await _mediator.Send(command);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(tacheId);

        _liensTachesServiceMock.Verify(
            x => x.GetLienTacheByIdAsync(tacheId, It.IsAny<CancellationToken>()),
            Times.Once);

        _tachesServiceMock.Verify(
            x => x.UpdateTacheAsync(It.IsAny<Tache>(), It.IsAny<CancellationToken>()),
            Times.Once);

        _dbContextMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task ModifierTache_When_Tache_Not_Found_Should_Propagate_Exception()
    {
        // Arrange
        var tacheId = Guid.NewGuid();
        var moduleId = Guid.NewGuid();

        var tache = new Tache
        {
            Id = tacheId,
            ModuleId = moduleId,
            Titre = "Tâche mise à jour",
            Description = "Description mise à jour",
            Statut = TacheStatut.Brouillon,
            Criticite = TacheCriticite.Normal,
            Type = TacheType.Etude,
            Categorie = TacheCategorie.Production
        };

        var command = new ModifierTacheCommand { Tache = tache };

        _liensTachesServiceMock
            .Setup(x => x.GetLienTacheByIdAsync(tache.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new LienTache { Id = tacheId, ModuleId = moduleId });

        _tachesServiceMock
            .Setup(x => x.UpdateTacheAsync(It.IsAny<Tache>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Tâche introuvable"));

        // Act
        Func<Task> act = async () => await _mediator.Send(command);

        // Assert
        await act.Should().ThrowAsync<Exception>();

        _dbContextMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
