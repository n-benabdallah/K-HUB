using AutoMapper;
using FluentAssertions;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Infrastructure.SqlServer;
using Hkn.Infrastructure.SqlServer.Interceptors;
using Hkn.Module.Notes.Mappings;
using Hkn.Module.Notes.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;

namespace Hkn.Module.Notes.IntegrationTests.Services;

[TestFixture]
public class NotesServiceIntegrationTests
{
    private SqliteConnection _connection = null!;
    private HokenDbContext _db = null!;
    private NotesService _service = null!;
    private IMapper _mapper = null!;

    [SetUp]
    public void Setup()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var interceptor = new AuditableInterceptor();
        var options = new DbContextOptionsBuilder<HokenDbContext>()
            .UseSqlite(_connection)
            .AddInterceptors(interceptor)
            .Options;

        _db = new HokenDbContext(options);

        _db.Database.EnsureCreated();
        _db.Database.ExecuteSqlRaw("PRAGMA foreign_keys = ON;");

        var loggerFactory = LoggerFactory.Create(builder => { });
        var config = new MapperConfiguration(cfg => cfg.AddMaps(typeof(NoteProfile).Assembly), loggerFactory);
        _mapper = config.CreateMapper();

        _service = new NotesService(Mock.Of<ILogger<NotesService>>(), _db, _mapper);
    }

    [TearDown]
    public async Task Cleanup()
    {
        await _db.DisposeAsync();
        await _connection.DisposeAsync();
    }

    [Test]
    public async Task CreateNoteAsync_ShouldSetCreationAndModificationDates()
    {
        var note = new Note { Id = Guid.NewGuid(), ModuleId = Guid.NewGuid(), Commentaire = "test" };

        var result = await _service.CreateNoteAsync(note);
        await _db.SaveChangesAsync();

        var entity = await _db.Notes.FindAsync(note.ModuleId);
        entity.Should().NotBeNull();
        entity.CreationDate.Should().NotBe(default);
        entity.ModificationDate.Should().NotBe(default);
    }

    [Test]
    public async Task UpdateNoteAsync_ShouldUpdateModificationDate()
    {
        var entity = NoteEntityFactory.Create(commentaire: "initial");
        _db.Notes.Add(entity);
        await _db.SaveChangesAsync();

        var dto = new Note { Id = entity.ApplicationId, ModuleId = entity.Id, Commentaire = "updated" };
        await _service.UpdateNoteAsync(dto);
        await _db.SaveChangesAsync();

        var updated = await _db.Notes.FindAsync(entity.Id);
        updated.Commentaire.Should().Be("updated");
        updated.ModificationDate.Should().BeAfter(entity.CreationDate);
    }

    [Test]
    public async Task FilterNotesAsync_ShouldReturnMatchingNotes_WhenCommentaireMatches()
    {
        var noteEntity1 = NoteEntityFactory.Create(commentaire: "abc");
        var noteEntity2 = NoteEntityFactory.Create(commentaire: "xyz");
        _db.Notes.AddRange(noteEntity1, noteEntity2);
        await _db.SaveChangesAsync();

        var filtre = new NoteFiltre { Commentaire = "abc" };

        var result = await _service.FilterNotesAsync(filtre);

        result.Should().HaveCount(1);
        result[0].Commentaire.Should().Contain("abc");
    }

    [Test]
    public async Task FilterNotesAsync_ShouldApplyStatutFilter()
    {
        var noteEntity1 = NoteEntityFactory.Create();
        var noteEntity2 = NoteEntityFactory.Create();
        noteEntity2.Statut = Hkn.Domain.Modules.Notes.Enums.NoteStatutEnum.Publie;
        _db.Notes.AddRange(noteEntity1, noteEntity2);
        await _db.SaveChangesAsync();

        var filtre = new NoteFiltre { Statut = Hkn.Application.Modules.Notes.Enums.NoteStatut.Brouillon };

        var result = await _service.FilterNotesAsync(filtre);

        result.Should().HaveCount(1);
        result[0].Statut.Should().Be(Hkn.Application.Modules.Notes.Enums.NoteStatut.Brouillon);
    }

    [Test]
    public async Task ListNotesByIdsAsync_ShouldReturnNotes_WhenIdsMatch()
    {
        var n1 = NoteEntityFactory.Create();
        var n2 = NoteEntityFactory.Create();
        _db.Notes.AddRange(n1, n2);
        await _db.SaveChangesAsync();

        var ids = new[] { n1.ApplicationId, n2.ApplicationId };
        var result = await _service.ListNotesByIdsAsync(ids);

        result.Should().HaveCount(2);
    }

    [Test]
    public async Task DeleteNoteAsync_ShouldSetEstSupprime_WhenInterceptorRuns()
    {
        var note = NoteEntityFactory.Create();
        _db.Notes.Add(note);
        await _db.SaveChangesAsync();

        await _service.DeleteNoteAsync(note.Id);
        await _db.SaveChangesAsync(); // Interceptor triggers here

        var updated = await _db.Notes.FindAsync(note.Id);
        updated.EstSupprime.Should().BeTrue();
        updated.SuppressionDate.Should().NotBeNull();
    }

    [Test]
    public async Task RestoreNoteAsync_ShouldClearEstSupprime_WhenInterceptorRuns()
    {
        var note = NoteEntityFactory.Create();
        note.EstSupprime = true;
        note.SuppressionDate = DateTimeOffset.UtcNow;

        _db.Notes.Add(note);
        await _db.SaveChangesAsync();

        await _service.RestoreNoteAsync(note.Id);
        await _db.SaveChangesAsync();

        var updated = await _db.Notes.FindAsync(note.Id);
        updated.EstSupprime.Should().BeFalse();
        updated.SuppressionDate.Should().BeNull();
    }
}