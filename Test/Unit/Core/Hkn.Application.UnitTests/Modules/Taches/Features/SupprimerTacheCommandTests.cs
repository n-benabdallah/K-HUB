using AutoMapper;
using FluentAssertions;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Taches.Features;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace Hkn.Application.UnitTests.Modules.Taches.Features;

[TestFixture]
public class SupprimerTacheCommandTests
{
    private Mock<ITachesService> _tachesServiceMock = null!;
    private Mock<ILiensTachesService> _liensTachesServiceMock = null!;
    private Mock<IHokenDbContext> _dbContextMock = null!;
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

        var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());
        var mapper = new MapperConfiguration(cfg =>
        {
            cfg.AddMaps(typeof(SupprimerTacheCommand).Assembly);
        }, loggerFactory).CreateMapper();

        var services = new ServiceCollection();
        services.AddSingleton(mapper);
        services.AddSingleton(loggerFactory);
        services.AddSingleton(_tachesServiceMock.Object);
        services.AddSingleton(_liensTachesServiceMock.Object);
        services.AddSingleton(_dbContextMock.Object);

        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(SupprimerTacheCommand).Assembly));

        _mediator = services.BuildServiceProvider().GetRequiredService<IMediator>();
    }

    [Test]
    public async Task SupprimerTache_Should_Delete_Tache_And_Lien()
    {
        // Arrange
        var id = Guid.NewGuid();
        var moduleId = Guid.NewGuid();

        _liensTachesServiceMock
            .Setup(x => x.GetLienTacheByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new LienTache { Id = id, ModuleId = moduleId });

        _tachesServiceMock
            .Setup(x => x.GetTacheByIdAsync(moduleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Tache
            {
                Id = moduleId,
                ModuleId = moduleId,
                Titre = "Tâche à supprimer"
                // ajoute ici d'autres required si ton modèle en a
            });

        _tachesServiceMock
            .Setup(x => x.DeleteTacheAsync(moduleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Tache
            {
                Id = moduleId,
                ModuleId = moduleId,
                Titre = "Tâche à supprimer"
            });

        _liensTachesServiceMock
            .Setup(x => x.DeleteLienTacheAsync(id, It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new LienTache { Id = id, ModuleId = moduleId });

        // Act
        var result = await _mediator.Send(new SupprimerTacheCommand { Id = id });

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(moduleId);

        _liensTachesServiceMock.Verify(
            x => x.GetLienTacheByIdAsync(id, It.IsAny<CancellationToken>()),
            Times.Once);

        _tachesServiceMock.Verify(
            x => x.GetTacheByIdAsync(moduleId, It.IsAny<CancellationToken>()),
            Times.Once);

        _tachesServiceMock.Verify(
            x => x.DeleteTacheAsync(moduleId, It.IsAny<CancellationToken>()),
            Times.Once);

        _liensTachesServiceMock.Verify(
            x => x.DeleteLienTacheAsync(id, It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Once);

        _dbContextMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task SupprimerTache_When_LienTache_Not_Found_Should_Propagate_Exception()
    {
        // Arrange
        var id = Guid.NewGuid();

        _liensTachesServiceMock
            .Setup(x => x.GetLienTacheByIdAsync(id, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Lien de tâche introuvable"));

        // Act
        Func<Task> act = async () =>
            await _mediator.Send(new SupprimerTacheCommand { Id = id });

        // Assert
        await act.Should().ThrowAsync<Exception>();

        _tachesServiceMock.Verify(
            x => x.GetTacheByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);

        _tachesServiceMock.Verify(
            x => x.DeleteTacheAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);

        _liensTachesServiceMock.Verify(
            x => x.DeleteLienTacheAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);

        _dbContextMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task SupprimerTache_When_Tache_Not_Found_Should_Propagate_Exception()
    {
        // Arrange
        var id = Guid.NewGuid();
        var moduleId = Guid.NewGuid();

        _liensTachesServiceMock
            .Setup(x => x.GetLienTacheByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new LienTache { Id = id, ModuleId = moduleId });

        _tachesServiceMock
            .Setup(x => x.GetTacheByIdAsync(moduleId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Tâche introuvable"));

        // Act
        Func<Task> act = async () =>
            await _mediator.Send(new SupprimerTacheCommand { Id = id });

        // Assert
        await act.Should().ThrowAsync<Exception>();

        _tachesServiceMock.Verify(
            x => x.DeleteTacheAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);

        _liensTachesServiceMock.Verify(
            x => x.DeleteLienTacheAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);

        _dbContextMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
