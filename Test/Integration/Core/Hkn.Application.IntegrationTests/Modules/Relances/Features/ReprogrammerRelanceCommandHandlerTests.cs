using System.Reflection;
using AutoMapper;
using FluentAssertions;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Relances.Enums;
using Hkn.Application.Modules.Relances.Features;
using Hkn.Application.Modules.Relances.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Moq;

namespace Hkn.Application.IntegrationTests.Modules.Relances.Features;

[TestFixture]
public class ReprogrammerRelanceCommandHandlerTests
{
    private Mock<IHokenDbContext> _dbContextMock = null!;
    private Mock<IMapper> _mapperMock = null!;
    private Mock<IMediator> _mediatorMock = null!;
    private IRequestHandler<ReprogrammerRelanceCommand, Relance> _handler = null!;

    private Mock<DatabaseFacade> _dbFacadeMock = null!;
    private Mock<IDbContextTransaction> _transactionMock = null!;

    /// <summary>
    /// Petit DbContext factice juste pour pouvoir construire un DatabaseFacade.
    /// </summary>
    private class FakeEfDbContext : DbContext
    {
        public FakeEfDbContext()
            : base(new DbContextOptionsBuilder<FakeEfDbContext>().Options)
        {
        }
    }

    [SetUp]
    public void SetUp()
    {
        _dbContextMock = new Mock<IHokenDbContext>();
        _mapperMock = new Mock<IMapper>();
        _mediatorMock = new Mock<IMediator>();

        // --- Fake DatabaseFacade + transaction EF ---
        var fakeEfContext = new FakeEfDbContext();

        _transactionMock = new Mock<IDbContextTransaction>();
        _transactionMock.Setup(t => t.CommitAsync(It.IsAny<CancellationToken>()))
                        .Returns(Task.CompletedTask);
        _transactionMock.Setup(t => t.RollbackAsync(It.IsAny<CancellationToken>()))
                        .Returns(Task.CompletedTask);
        _transactionMock.Setup(t => t.DisposeAsync())
                        .Returns(ValueTask.CompletedTask);

        _dbFacadeMock = new Mock<DatabaseFacade>(fakeEfContext);
        _dbFacadeMock
            .Setup(d => d.BeginTransactionAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(_transactionMock.Object);

        _dbContextMock
            .SetupGet(c => c.DatabaseFacade)
            .Returns(_dbFacadeMock.Object);

        // (le handler ne fait pas de SaveChangesAsync, donc pas de Setup/Verify là-dessus)

        // --- Instanciation du Handler interne via reflection ---
        var handlerType = typeof(ReprogrammerRelanceCommand)
            .GetNestedType("Handler", BindingFlags.NonPublic);

        handlerType.Should().NotBeNull("le Handler interne doit exister");

        _handler = (IRequestHandler<ReprogrammerRelanceCommand, Relance>)Activator.CreateInstance(
            handlerType!,
            _mapperMock.Object,
            _dbContextMock.Object,
            _mediatorMock.Object
        )!;
    }

    [Test]
    public async Task ReprogrammerRelanceCommand_Should_Recreate_Relance_And_Commit_Transaction()
    {
        // ARRANGE
        var oldRelanceId = Guid.NewGuid();
        var oldModuleId = Guid.NewGuid();
        var newModuleId = Guid.NewGuid();

        var requestRelance = new Relance
        {
            Id = oldRelanceId,
            ModuleId = oldModuleId,
            Statut = RelanceStatut.Cree,
            Frequence = RelanceFrequence.Mensuel,
            Methode = RelanceMethode.Mail,
            DebutDate = DateTimeOffset.UtcNow.AddDays(1),
            FinDate = DateTimeOffset.UtcNow.AddDays(10)
        };

        var command = new ReprogrammerRelanceCommand
        {
            Relance = requestRelance
        };

        var lienInitial = new LienRelance
        {
            Id = oldRelanceId,
            ModuleId = oldModuleId,
            CoucheMetierId = Guid.NewGuid(),
            CoucheMetier = LienRelanceCoucheMetier.Dossier,
            Module = LienRelanceModule.ModuleRelances
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<RecupererRelanceParIdQuery>(q => q.Id == oldRelanceId),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(lienInitial);

        _mapperMock
            .Setup(m => m.Map<Relance>(It.IsAny<Relance>()))
            .Returns((Relance r) => r);

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<SupprimerRelanceCommand>(c => c.Id == oldRelanceId),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Relance { Id = oldRelanceId, ModuleId = oldModuleId });

        _mapperMock
            .Setup(m => m.Map<CreerRelanceCommand>(It.IsAny<LienRelance>()))
            .Returns((LienRelance lien) => new CreerRelanceCommand
            {
                Statut = requestRelance.Statut,
                Type = RelanceType.DemandeRIB,
                Frequence = requestRelance.Frequence,
                Methode = requestRelance.Methode,
                DebutDate = requestRelance.DebutDate,
                FinDate = requestRelance.FinDate,
                CoucheMetier = lien.CoucheMetier,
                CoucheMetierId = lien.CoucheMetierId,
                Module = lien.Module
            });

        var nouvelleRelance = new Relance
        {
            Id = Guid.NewGuid(),
            ModuleId = newModuleId,
            Statut = RelanceStatut.Cree,
            Frequence = requestRelance.Frequence,
            Methode = requestRelance.Methode,
            DebutDate = requestRelance.DebutDate,
            FinDate = requestRelance.FinDate
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.IsAny<CreerRelanceCommand>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(nouvelleRelance);

        // ACT
        var result = await _handler.Handle(command, CancellationToken.None);

        // ASSERT
        result.Should().NotBeNull();
        result.Id.Should().Be(nouvelleRelance.Id);
        result.ModuleId.Should().Be(newModuleId);
        result.Statut.Should().Be(RelanceStatut.Cree);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<RecupererRelanceParIdQuery>(q => q.Id == oldRelanceId),
                It.IsAny<CancellationToken>()),
            Times.Once);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<SupprimerRelanceCommand>(c => c.Id == oldRelanceId),
                It.IsAny<CancellationToken>()),
            Times.Once);

        _mediatorMock.Verify(
            m => m.Send(
                It.IsAny<CreerRelanceCommand>(),
                It.IsAny<CancellationToken>()),
            Times.Once);

        // Vérifier que la transaction a bien été ouverte et commit
        _dbFacadeMock.Verify(
            d => d.BeginTransactionAsync(It.IsAny<CancellationToken>()),
            Times.Once);

        _transactionMock.Verify(
            t => t.CommitAsync(It.IsAny<CancellationToken>()),
            Times.Once);

        _transactionMock.Verify(
            t => t.RollbackAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task ReprogrammerRelanceCommand_Should_Rollback_And_Throw_When_Creation_Fails()
    {
        // ARRANGE
        var oldRelanceId = Guid.NewGuid();
        var oldModuleId = Guid.NewGuid();

        var requestRelance = new Relance
        {
            Id = oldRelanceId,
            ModuleId = oldModuleId,
            Statut = RelanceStatut.Cree,
            Frequence = RelanceFrequence.Mensuel,
            Methode = RelanceMethode.Mail,
            DebutDate = DateTimeOffset.UtcNow.AddDays(1),
            FinDate = DateTimeOffset.UtcNow.AddDays(10)
        };

        var command = new ReprogrammerRelanceCommand
        {
            Relance = requestRelance
        };

        var lienInitial = new LienRelance
        {
            Id = oldRelanceId,
            ModuleId = oldModuleId,
            CoucheMetierId = Guid.NewGuid(),
            CoucheMetier = LienRelanceCoucheMetier.Dossier,
            Module = LienRelanceModule.ModuleRelances
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.IsAny<RecupererRelanceParIdQuery>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(lienInitial);

        _mapperMock
            .Setup(m => m.Map<Relance>(It.IsAny<Relance>()))
            .Returns((Relance r) => r);

        _mediatorMock
            .Setup(m => m.Send(
                It.IsAny<SupprimerRelanceCommand>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Relance { Id = oldRelanceId, ModuleId = oldModuleId });

        _mapperMock
            .Setup(m => m.Map<CreerRelanceCommand>(It.IsAny<LienRelance>()))
            .Returns(new CreerRelanceCommand
            {
                Statut = RelanceStatut.Cree,
                Type = RelanceType.DemandeRIB,
                Frequence = RelanceFrequence.Mensuel,
                Methode = RelanceMethode.Mail,
                DebutDate = requestRelance.DebutDate,
                FinDate = requestRelance.FinDate,
                CoucheMetier = LienRelanceCoucheMetier.Dossier,
                CoucheMetierId = lienInitial.CoucheMetierId,
                Module = LienRelanceModule.ModuleRelances
            });

        _mediatorMock
            .Setup(m => m.Send(
                It.IsAny<CreerRelanceCommand>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("boom"));

        // ACT
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // ASSERT
        var ex = await act.Should().ThrowAsync<Exception>();
        ex.Which.Message.Should().Be("boom");

        _dbFacadeMock.Verify(
            d => d.BeginTransactionAsync(It.IsAny<CancellationToken>()),
            Times.Once);

        _transactionMock.Verify(
            t => t.CommitAsync(It.IsAny<CancellationToken>()),
            Times.Never);

        _transactionMock.Verify(
            t => t.RollbackAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
