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
using NUnit.Framework;

namespace Hkn.Application.UnitTests.Modules.Taches.Features
{
    [TestFixture]
    public class TerminerTacheCommandTests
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

            var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());

            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddMaps(typeof(TerminerTacheCommand).Assembly);
            }, loggerFactory);

            _mapper = config.CreateMapper();

            var services = new ServiceCollection();

            services.AddSingleton(_mapper);
            services.AddSingleton(loggerFactory);
            services.AddSingleton(_tachesServiceMock.Object);
            services.AddSingleton(_liensTachesServiceMock.Object);
            services.AddSingleton(_dbContextMock.Object);

            services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssembly(typeof(TerminerTacheCommand).Assembly));

            _mediator = services.BuildServiceProvider().GetRequiredService<IMediator>();
        }

        [Test]
        public async Task TerminerTache_Should_Set_Statut_Termine_And_Set_Dates_If_Null()
        {
            // Arrange
            var id = Guid.NewGuid();
            var moduleId = Guid.NewGuid();

            _liensTachesServiceMock
                .Setup(x => x.GetLienTacheByIdAsync(id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new LienTache { Id = id, ModuleId = moduleId });

            var existingTache = new Tache
            {
                Id = moduleId,
                ModuleId = moduleId,
                Titre = "Tâche à terminer",
                Statut = TacheStatut.EnCours,
                DebutTraitementDate = null,
                FinTraitementDate = null
            };

            _tachesServiceMock
                .Setup(x => x.GetTacheByIdAsync(moduleId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingTache);

            _tachesServiceMock
                .Setup(x => x.UpdateTacheAsync(It.IsAny<Tache>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Tache t, CancellationToken _) => t);

            var command = new TerminerTacheCommand { Id = id };

            // Act
            var result = await _mediator.Send(command);

            // Assert
            result.Should().NotBeNull();
            result.Statut.Should().Be(TacheStatut.Termine);
            result.DebutTraitementDate.Should().NotBeNull();
            result.FinTraitementDate.Should().NotBeNull();

            _liensTachesServiceMock.Verify(
                x => x.GetLienTacheByIdAsync(id, It.IsAny<CancellationToken>()),
                Times.Once);

            _tachesServiceMock.Verify(
                x => x.GetTacheByIdAsync(moduleId, It.IsAny<CancellationToken>()),
                Times.Once);

            _tachesServiceMock.Verify(
                x => x.UpdateTacheAsync(It.Is<Tache>(t =>
                        t.Statut == TacheStatut.Termine &&
                        t.DebutTraitementDate != null &&
                        t.FinTraitementDate != null),
                    It.IsAny<CancellationToken>()),
                Times.Once);

            _dbContextMock.Verify(
                x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Test]
        public async Task TerminerTache_Should_Not_Overwrite_Existing_Dates()
        {
            // Arrange
            var id = Guid.NewGuid();
            var moduleId = Guid.NewGuid();
            var existingDebut = DateTimeOffset.UtcNow.AddDays(-2);
            var existingFin = DateTimeOffset.UtcNow.AddDays(-1);

            _liensTachesServiceMock
                .Setup(x => x.GetLienTacheByIdAsync(id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new LienTache { Id = id, ModuleId = moduleId });

            var existingTache = new Tache
            {
                Id = moduleId,
                ModuleId = moduleId,
                Titre = "Tâche à terminer",
                Statut = TacheStatut.EnCours,
                DebutTraitementDate = existingDebut,
                FinTraitementDate = existingFin
            };

            _tachesServiceMock
                .Setup(x => x.GetTacheByIdAsync(moduleId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingTache);

            _tachesServiceMock
                .Setup(x => x.UpdateTacheAsync(It.IsAny<Tache>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Tache t, CancellationToken _) => t);

            var command = new TerminerTacheCommand { Id = id };

            // Act
            var result = await _mediator.Send(command);

            // Assert
            result.Statut.Should().Be(TacheStatut.Termine);
            result.DebutTraitementDate.Should().Be(existingDebut);
            result.FinTraitementDate.Should().Be(existingFin);

            _tachesServiceMock.Verify(
                x => x.UpdateTacheAsync(It.Is<Tache>(t =>
                        t.Statut == TacheStatut.Termine &&
                        t.DebutTraitementDate == existingDebut &&
                        t.FinTraitementDate == existingFin),
                    It.IsAny<CancellationToken>()),
                Times.Once);

            _dbContextMock.Verify(
                x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Test]
        public async Task TerminerTache_When_Already_Termine_Should_Throw_And_Not_Update()
        {
            // Arrange
            var id = Guid.NewGuid();
            var moduleId = Guid.NewGuid();

            _liensTachesServiceMock
                .Setup(x => x.GetLienTacheByIdAsync(id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new LienTache { Id = id, ModuleId = moduleId });

            var existingTache = new Tache
            {
                Id = moduleId,
                ModuleId = moduleId,
                Titre = "Tâche déjà terminée",
                Statut = TacheStatut.Termine,
                DebutTraitementDate = DateTimeOffset.UtcNow.AddDays(-2),
                FinTraitementDate = DateTimeOffset.UtcNow.AddDays(-1)
            };

            _tachesServiceMock
                .Setup(x => x.GetTacheByIdAsync(moduleId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingTache);

            var command = new TerminerTacheCommand { Id = id };

            // Act
            Func<Task> act = async () =>
                await _mediator.Send(command);

            // Assert
            await act.Should().ThrowAsync<ArgumentException>()
                .WithMessage("Cette tâche est déjà terminée.");

            _tachesServiceMock.Verify(
                x => x.UpdateTacheAsync(It.IsAny<Tache>(), It.IsAny<CancellationToken>()),
                Times.Never);

            _dbContextMock.Verify(
                x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Never);
        }
    }
}
