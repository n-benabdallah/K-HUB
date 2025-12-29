using FluentAssertions;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Application.Modules.Taches.Features;
using Hkn.Application.Modules.Taches.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Moq;
using System.Reflection;

namespace Hkn.Application.IntegrationTests.Modules.Taches.Features;

[TestFixture]
public class RestaurerTacheCascadeCommandTests
{
    private Mock<IHokenDbContext> _dbContextMock = null!;
    private Mock<IMediator> _mediatorMock = null!;
    private Mock<DatabaseFacade> _databaseFacadeMock = null!;
    private Mock<IDbContextTransaction> _transactionMock = null!;

    private object CreateHandler()
    {
        var handlerType = typeof(RestaurerTacheCascadeCommand)
            .GetNestedType("Handler", BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("Handler type not found.");

        var instance = Activator.CreateInstance(
            handlerType,
            _dbContextMock.Object,
            _mediatorMock.Object);

        return instance ?? throw new InvalidOperationException("Unable to create Handler instance.");
    }

    private async Task<Tache> InvokeHandle(object handler, RestaurerTacheCascadeCommand command)
    {
        var handlerType = handler.GetType();
        var handleMethod = handlerType.GetMethod("Handle")
                           ?? throw new InvalidOperationException("Handle method not found.");

        var task = (Task<Tache>)handleMethod.Invoke(
            handler,
            new object[] { command, CancellationToken.None })!;

        return await task;
    }

    [SetUp]
    public void Setup()
    {
        _dbContextMock = new Mock<IHokenDbContext>();
        _mediatorMock = new Mock<IMediator>();

        // DbContext minimal pour fournir un DatabaseFacade concret
        var options = new DbContextOptions<DbContext>();
        var efContext = new DbContext(options);

        _databaseFacadeMock = new Mock<DatabaseFacade>(efContext);
        _transactionMock = new Mock<IDbContextTransaction>();

        _databaseFacadeMock
            .Setup(d => d.BeginTransactionAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(_transactionMock.Object);

        _dbContextMock
            .SetupGet(c => c.DatabaseFacade)
            .Returns(_databaseFacadeMock.Object);

        _dbContextMock
            .Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
    }

    [Test]
    public async Task RestaurerTacheCascade_Should_Restore_Notes_Then_Tache_And_Commit()
    {
        // Arrange
        var tacheId = Guid.NewGuid();
        var suppressionToken = Guid.NewGuid();

        var lienNoteId = Guid.NewGuid();
        var lienNote = new LienNote
        {
            Id = lienNoteId,
            ModuleId = Guid.NewGuid()
        };

        var liensNotes = new List<LienNote> { lienNote };

        var restoredNote = new Note
        {
            Id = lienNote.Id,
            ModuleId = lienNote.ModuleId
        };

        var restoredTache = new Tache
        {
            Id = tacheId,
            ModuleId = tacheId,
            Titre = "Tâche restaurée"
        };

        // 1) Récupérer le token de suppression
        _mediatorMock
            .Setup(m => m.Send(
                It.IsAny<RecupererLienTacheSuppressionTokenQuery>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(suppressionToken);

        // 2) Filtrer les liens de notes associés à la tâche + token
        _mediatorMock
            .Setup(m => m.Send(
                It.IsAny<FiltrerLiensNotesQuery>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(liensNotes);

        // 3) Restaurer chaque note
        _mediatorMock
            .Setup(m => m.Send(
                It.IsAny<RestaurerNoteCommand>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(restoredNote);

        // 4) Restaurer la tâche
        _mediatorMock
            .Setup(m => m.Send(
                It.IsAny<RestaurerTacheCommand>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(restoredTache);

        var command = new RestaurerTacheCascadeCommand
        {
            Id = tacheId
        };

        var handler = CreateHandler();

        // Act
        var result = await InvokeHandle(handler, command);

        // Assert – résultat
        result.Should().NotBeNull();
        result.Id.Should().Be(tacheId);

        // Vérifie qu’on récupère le token de suppression
        _mediatorMock.Verify(m => m.Send(
                It.Is<RecupererLienTacheSuppressionTokenQuery>(q => q.Id == tacheId),
                It.IsAny<CancellationToken>()),
            Times.Once);

        // Vérifie appel du filtre des liens de notes
        _mediatorMock.Verify(m => m.Send(
                It.Is<FiltrerLiensNotesQuery>(q =>
                    q.Filtre.CoucheMetier == LienNoteCoucheMetier.Tache &&
                    q.Filtre.CoucheMetierId == tacheId &&
                    q.Filtre.SuppressionToken == suppressionToken),
                It.IsAny<CancellationToken>()),
            Times.Once);

        // Vérifie qu’on a envoyé RestaurerNoteCommand pour chaque lien
        _mediatorMock.Verify(m => m.Send(
                It.Is<RestaurerNoteCommand>(c =>
                    c.Id == lienNoteId),
                It.IsAny<CancellationToken>()),
            Times.Once);

        // Vérifie qu’on a bien envoyé la commande de restauration de tâche
        _mediatorMock.Verify(m => m.Send(
                It.Is<RestaurerTacheCommand>(c =>
                    c.Id == tacheId),
                It.IsAny<CancellationToken>()),
            Times.Once);

        // SaveChanges + Commit
        _dbContextMock.Verify(
            c => c.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);

        _transactionMock.Verify(
            t => t.CommitAsync(It.IsAny<CancellationToken>()),
            Times.Once);

        _transactionMock.Verify(
            t => t.RollbackAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task RestaurerTacheCascade_When_Inner_Command_Fails_Should_Rollback_And_Propagate_Exception()
    {
        // Arrange
        var tacheId = Guid.NewGuid();

        _mediatorMock
            .Setup(m => m.Send(
                It.IsAny<RecupererLienTacheSuppressionTokenQuery>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Erreur lors de la récupération du token"));

        var command = new RestaurerTacheCascadeCommand
        {
            Id = tacheId
        };

        var handler = CreateHandler();

        // Act
        Func<Task> act = async () =>
            await InvokeHandle(handler, command);

        // Assert
        await act.Should().ThrowAsync<Exception>()
            .WithMessage("Erreur lors de la récupération du token");

        _transactionMock.Verify(
            t => t.RollbackAsync(It.IsAny<CancellationToken>()),
            Times.Once);

        _transactionMock.Verify(
            t => t.CommitAsync(It.IsAny<CancellationToken>()),
            Times.Never);

        _dbContextMock.Verify(
            c => c.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
