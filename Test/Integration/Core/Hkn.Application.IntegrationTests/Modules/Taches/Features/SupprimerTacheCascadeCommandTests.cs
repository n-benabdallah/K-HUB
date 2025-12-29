using FluentAssertions;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Application.Modules.Taches.Features;
using Hkn.Application.Modules.Taches.Models;
using MediatR;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Moq;
using System.Reflection;

namespace Hkn.Application.IntegrationTests.Modules.Taches.Features;

[TestFixture]
public class SupprimerTacheCascadeCommandTests
{
    private Mock<IHokenDbContext> _dbContextMock = null!;
    private Mock<IMediator> _mediatorMock = null!;
    private Mock<DatabaseFacade> _databaseFacadeMock = null!;
    private Mock<IDbContextTransaction> _transactionMock = null!;
    private SqliteConnection _connection = null!;
    private DbContext _efContext = null!;

    private object CreateHandler()
    {
        var handlerType = typeof(SupprimerTacheCascadeCommand)
            .GetNestedType("Handler", BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("Handler type not found.");

        var instance = Activator.CreateInstance(
            handlerType,
            _dbContextMock.Object,
            _mediatorMock.Object);

        return instance ?? throw new InvalidOperationException("Unable to create Handler instance.");
    }

    private async Task<Tache> InvokeHandle(object handler, SupprimerTacheCascadeCommand command)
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

        // SQLite in-memory : vivant tant que la connexion reste ouverte
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<DbContext>()
            .UseSqlite(_connection)
            .Options;

        _efContext = new DbContext(options);

        // Même si on n'a pas de DbSet ici, on reste cohérent avec la config SQLite
        _efContext.Database.EnsureCreated();
        _efContext.Database.ExecuteSqlRaw("PRAGMA foreign_keys = ON;");

        _databaseFacadeMock = new Mock<DatabaseFacade>(_efContext);
        _transactionMock = new Mock<IDbContextTransaction>();

        _transactionMock
            .Setup(t => t.DisposeAsync())
            .Returns(ValueTask.CompletedTask);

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

    [TearDown]
    public void TearDown()
    {
        _efContext?.Dispose();
        _connection?.Dispose();
    }

    [Test]
    public async Task SupprimerTacheCascade_Should_Delete_Notes_Then_Tache_And_Commit()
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

        var deletedNote = new Note
        {
            Id = lienNote.Id,
            ModuleId = lienNote.ModuleId
        };

        var deletedTache = new Tache
        {
            Id = tacheId,
            ModuleId = tacheId,
            Titre = "Tâche supprimée"
        };

        // 1) Filtrer les liens de notes associés
        _mediatorMock
            .Setup(m => m.Send(
                It.IsAny<FiltrerLiensNotesQuery>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(liensNotes);

        // 2) Suppression de chaque note
        _mediatorMock
            .Setup(m => m.Send(
                It.IsAny<SupprimerNoteCommand>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(deletedNote);

        // 3) Suppression de la tâche
        _mediatorMock
            .Setup(m => m.Send(
                It.IsAny<SupprimerTacheCommand>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(deletedTache);

        var command = new SupprimerTacheCascadeCommand
        {
            Id = tacheId,
            SuppressionToken = suppressionToken
        };

        var handler = CreateHandler();

        // Act
        var result = await InvokeHandle(handler, command);

        // Assert – résultat
        result.Should().NotBeNull();
        result.Id.Should().Be(tacheId);

        // Vérifie appel du filtre des liens de notes
        _mediatorMock.Verify(m => m.Send(
                It.Is<FiltrerLiensNotesQuery>(q =>
                    q.Filtre.CoucheMetier == LienNoteCoucheMetier.Tache &&
                    q.Filtre.CoucheMetierId == tacheId &&
                    q.Filtre.NoteFiltre.InclureSupprime == false),
                It.IsAny<CancellationToken>()),
            Times.Once);

        // Vérifie qu’on a envoyé SupprimerNoteCommand pour chaque lien
        _mediatorMock.Verify(m => m.Send(
                It.Is<SupprimerNoteCommand>(c =>
                    c.Id == lienNoteId &&
                    c.SuppressionToken == suppressionToken),
                It.IsAny<CancellationToken>()),
            Times.Once);

        // Vérifie qu’on a bien envoyé la commande de suppression de tâche
        _mediatorMock.Verify(m => m.Send(
                It.Is<SupprimerTacheCommand>(c =>
                    c.Id == tacheId &&
                    c.SuppressionToken == suppressionToken),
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
    public async Task SupprimerTacheCascade_When_Inner_Command_Fails_Should_Rollback_And_Propagate_Exception()
    {
        // Arrange
        var tacheId = Guid.NewGuid();

        _mediatorMock
            .Setup(m => m.Send(
                It.IsAny<FiltrerLiensNotesQuery>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Erreur lors du filtrage des liens"));

        var command = new SupprimerTacheCascadeCommand
        {
            Id = tacheId
        };

        var handler = CreateHandler();

        // Act
        Func<Task> act = async () =>
            await InvokeHandle(handler, command);

        // Assert
        await act.Should().ThrowAsync<Exception>()
            .WithMessage("Erreur lors du filtrage des liens");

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
