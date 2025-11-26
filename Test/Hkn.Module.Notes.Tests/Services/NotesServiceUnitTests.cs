using AutoMapper;
using FluentAssertions;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Domain.Modules.Notes.Entities;
using Hkn.Module.Notes.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;

namespace Hkn.Module.Notes.Tests.Services;

[TestFixture]
public class NotesServiceTests
{
    private Mock<IHokenDbContext> _dbContextMock;
    private Mock<IMapper> _mapperMock;
    private Mock<ILogger<NotesService>> _loggerMock;
    private NotesService _service;
    private Mock<DbSet<NoteEntity>> _mockNotesSet;
    private List<NoteEntity> _notesData;

    [SetUp]
    public void Setup()
    {
        _dbContextMock = new Mock<IHokenDbContext>();
        _mapperMock = new Mock<IMapper>();
        _loggerMock = new Mock<ILogger<NotesService>>();
        _notesData = new List<NoteEntity>();
        _mockNotesSet = CreateMockDbSet(_notesData);
        _dbContextMock.Setup(c => c.Notes).Returns(_mockNotesSet.Object);
        _service = new NotesService(_loggerMock.Object, _dbContextMock.Object, _mapperMock.Object);
    }

    private Mock<DbSet<NoteEntity>> CreateMockDbSet(List<NoteEntity> data)
    {
        var queryable = data.AsQueryable();
        var mockSet = new Mock<DbSet<NoteEntity>>();
        mockSet.As<IQueryable<NoteEntity>>().Setup(m => m.Provider).Returns(queryable.Provider);
        mockSet.As<IQueryable<NoteEntity>>().Setup(m => m.Expression).Returns(queryable.Expression);
        mockSet.As<IQueryable<NoteEntity>>().Setup(m => m.ElementType).Returns(queryable.ElementType);
        mockSet.As<IQueryable<NoteEntity>>().Setup(m => m.GetEnumerator()).Returns(() => queryable.GetEnumerator());
        mockSet.Setup(m => m.AddAsync(It.IsAny<NoteEntity>(), It.IsAny<CancellationToken>()))
               .Callback<NoteEntity, CancellationToken>((entity, _) => data.Add(entity))
               .ReturnsAsync((NoteEntity entity, CancellationToken _) =>
                   new Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<NoteEntity>(null));
        return mockSet;
    }

    [Test]
    public async Task CreateNoteAsync_ShouldMapAndAddEntity()
    {
        var note = new Note { Id = Guid.NewGuid(), ModuleId = Guid.NewGuid(), Commentaire = "test" };
        var entity = NoteEntityFactory.Create(id: note.ModuleId, applicationId: note.Id, commentaire: "test");

        _mapperMock.Setup(m => m.Map<NoteEntity>(note)).Returns(entity);
        _mapperMock.Setup(m => m.Map<Note>(entity)).Returns(note);

        var result = await _service.CreateNoteAsync(note);

        _dbContextMock.Verify(c => c.Notes.AddAsync(entity, It.IsAny<CancellationToken>()), Times.Once);
        result.Should().Be(note);
        _notesData.Should().Contain(entity);
    }

    [Test]
    public async Task UpdateNoteAsync_ShouldModifyCommentaire_WhenValid()
    {
        var entity = NoteEntityFactory.Create();
        _notesData.Add(entity);
        _dbContextMock.Setup(c => c.Notes.FindAsync(new object[] { entity.Id }, It.IsAny<CancellationToken>()))
                      .ReturnsAsync(entity);

        var dto = new Note { Id = entity.ApplicationId, ModuleId = entity.Id, Commentaire = "updated" };
        _mapperMock.Setup(m => m.Map(dto, entity)).Callback(() => entity.Commentaire = dto.Commentaire);
        _mapperMock.Setup(m => m.Map<Note>(entity)).Returns(dto);

        var result = await _service.UpdateNoteAsync(dto);

        result.Commentaire.Should().Be("updated");
        entity.Commentaire.Should().Be("updated");
    }

    [Test]
    public void UpdateNoteAsync_ShouldThrow_WhenNoteNotFound()
    {
        var note = new Note { ModuleId = Guid.NewGuid() };
        _dbContextMock.Setup(c => c.Notes.FindAsync(new object[] { note.ModuleId }, It.IsAny<CancellationToken>()))
                      .ReturnsAsync((NoteEntity)null);

        Func<Task> act = async () => await _service.UpdateNoteAsync(note);
        act.Should().ThrowAsync<ArgumentException>().WithMessage("Cette note n'existe pas.");
    }

    [Test]
    public async Task DeleteNoteAsync_ShouldCallFindAsync_WhenValid()
    {
        var entity = NoteEntityFactory.Create();
        _notesData.Add(entity);
        _dbContextMock.Setup(c => c.Notes.FindAsync(new object[] { entity.Id }, It.IsAny<CancellationToken>()))
                      .ReturnsAsync(entity);

        await _service.DeleteNoteAsync(entity.Id);

        // Vérifie que la méthode a bien récupéré l'entité
        _dbContextMock.Verify(c => c.Notes.FindAsync(new object[] { entity.Id }, It.IsAny<CancellationToken>()), Times.Once);

        // On ne teste pas EstSupprime ici (plutôt dans les tests d'intégration) car c'est l'interceptor qui le fait lors de SaveChangesAsync
    }

    [Test]
    public async Task RestoreNoteAsync_ShouldCallFindAsync_WhenValid()
    {
        var entity = NoteEntityFactory.Create();
        entity.EstSupprime = true;
        _notesData.Add(entity);
        _dbContextMock.Setup(c => c.Notes.FindAsync(new object[] { entity.Id }, It.IsAny<CancellationToken>()))
                      .ReturnsAsync(entity);

        await _service.RestoreNoteAsync(entity.Id);

        _dbContextMock.Verify(c => c.Notes.FindAsync(new object[] { entity.Id }, It.IsAny<CancellationToken>()), Times.Once);
    }
    
    //[Test]
    //public async Task FilterNotesAsync_ShouldReturnMatchingNotes_WhenCommentaireMatches()
    //{
    //    _notesData.Add(NoteEntityFactory.Create(commentaire: "abc"));
    //    _notesData.Add(NoteEntityFactory.Create(commentaire: "xyz"));

    //    var filtre = new NoteFiltre { Commentaire = "abc" };
    //    var result = await _service.FilterNotesAsync(filtre);

    //    result.Should().HaveCount(1);
    //    result[0].Commentaire.Should().Be("abc");
    //}

    //[Test]
    //public async Task ListNotesByIdsAsync_ShouldReturnNotes_WhenIdsMatch()
    //{
    //    var n1 = NoteEntityFactory.Create();
    //    var n2 = NoteEntityFactory.Create();
    //    _notesData.AddRange(new[] { n1, n2 });

    //    var ids = new[] { n1.ApplicationId, n2.ApplicationId };
    //    var result = await _service.ListNotesByIdsAsync(ids);

    //    result.Should().HaveCount(2);
    //}
}
