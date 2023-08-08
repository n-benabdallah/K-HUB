using AutoMapper;
using Bogus;
using Castle.Core.Logging;
using FluentAssertions;
using Hkn.Application.Common;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Core.Exceptions;
using Hkn.Domain.Enums;
using Hkn.Domain.Notes;
using Hkn.Module.Notes.Profiles;
using Hkn.Module.Notes.Services;
using Hkn.Module.Notes.UnitTests.Fixtures;
using Hkn.Persistence.SqlServer.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Hkn.Module.Notes.UnitTests.Services;

// README
// https://learn.microsoft.com/fr-fr/dotnet/core/testing/unit-testing-best-practices
// 

[Collection("Database collection")]
public class NotesServiceTests : IClassFixture<LoggerFixture<NotesService>>, IClassFixture<MapperFixture>
{
    private readonly ILogger<NotesService> _logger;
    private readonly HokenDbContext _context;
    private readonly IMapper _mapper;

    private readonly NotesService _notesService;

    public NotesServiceTests(
        LoggerFixture<NotesService> loggerFixture,
        DatabaseFixture databaseFixture,
        MapperFixture mapperFixture) 
    {
        _logger = loggerFixture.Logger;
        _context = databaseFixture.Context;
        _mapper = mapperFixture.Mapper;

        _context.ChangeTracker.Clear();

        _notesService = new NotesService(_logger, _context, _mapper);
    }

    [Fact(DisplayName = "Appelle GetNotesByRelatedAsync avec l'id d'une relation, retourne toutes les notes de la relation")]
    public async Task GetNotesAsync_RelatedId_ReturnsRelatedNotes()
    {
        // Prepare
        var relatedId = (await _context.Notes
            .AsNoTracking()
            .FirstAsync())
            .Related;

        var initialNotes = _mapper.Map<List<Note>>(
            await _context.Notes
            .Where(x => x.Related == relatedId)
            .AsNoTracking()
            .ToListAsync());

        // Act
        var queriedNotes = await _notesService.GetNotesByRelatedAsync(relatedId);

        // Assert
        queriedNotes.Should()
            .BeEquivalentTo(initialNotes);

        _context.ChangeTracker
            .Entries()
            .Should()
            .BeEmpty();
    }

    [Fact(DisplayName = "Appelle GetNotesAsync, retourne toutes les notes")]
    public async Task GetNotesAsync_ReturnsNotes()
    {
        // Prepare
        var initialNotes = _mapper.Map<List<Note>>(
            await _context.Notes
            .AsNoTracking()
            .ToListAsync());

        // Act
        var queriedNotes = await _notesService.GetNotesAsync();

        // Assert
        queriedNotes.Should()
            .BeEquivalentTo(initialNotes);

        _context.ChangeTracker
            .Entries()
            .Should()
            .BeEmpty();
    }

    [Fact(DisplayName = "Appelle GetNoteAsync avec l'id d'une note, retourne la note recherché")]
    public async Task GetNoteAsync_Note_ReturnsNote()
    {
        // Prepare
        var initialNote = _mapper.Map<Note>(
            await _context.Notes
            .AsNoTracking()
            .FirstAsync());

        // Act
        var queriedNote = await _notesService.GetNoteAsync(initialNote.Id);

        // Assert
        queriedNote.Should()
            .BeEquivalentTo(initialNote);

        _context.ChangeTracker
            .Entries()
            .Should()
            .BeEmpty();
    }

    [Fact(DisplayName = "Appelle CreateNoteAsync avec une nouvelle note, retourne la note ajouté")]
    public async Task CreateNoteAsync_Note_ReturnsNote()
    {
        // Prepare
        var initialNote = new Note
        {
            AccessLevel = AccessLevelEnum.Courtier,
            Related = Guid.NewGuid(),
            Text = new Faker().Lorem.Paragraphs(),
            Category = "Test category",
            CreatedById = Guid.NewGuid(),
        };

        // Act
        var createdNote = await _notesService.CreateNoteAsync(initialNote);
        await _context.SaveChangesAsync(); // Service are not allowed to persist the transaction

        // Assert
        createdNote.Should()
            .BeEquivalentTo(initialNote, config => config.Excluding(x => x.Id));

        var queriedNote = await _notesService.GetNoteAsync(createdNote.Id);
        createdNote.Should()
            .BeEquivalentTo(queriedNote);
    }

    [Fact(DisplayName = "Appelle UpdateNoteAsync avec note, retourne la note mise à jour")]
    public async Task UpdateNoteAsync_Note_ReturnsNote()
    {
        // Prepare
        var initialNote = _mapper.Map<Note>(await _context.Notes.FirstAsync());

        // Act
        initialNote.Text = new Faker().Lorem.Paragraphs(4);
        var updatedNote = await _notesService.UpdateNoteAsync(initialNote);
        await _context.SaveChangesAsync(); // Service are not allowed to persist the transaction

        // Assert
        updatedNote.Should()
            .BeEquivalentTo(initialNote);

        var queriedNote = await _notesService.GetNoteAsync(updatedNote.Id);
        updatedNote.Should()
            .BeEquivalentTo(queriedNote);
    }

    [Fact(DisplayName = "Appelle DeleteNoteAsync avec l'id d'une note, retourne la note supprimé")]
    public async Task DeleteNoteAsync_Note_ReturnsNote()
    {
        // Prepare
        var initialNote = _mapper.Map<Note>(await _context.Notes
            .AsNoTracking()
            .FirstAsync());

        // Act
        var deletedNote = await _notesService.DeleteNoteAsync(initialNote.Id);
        await _context.SaveChangesAsync(); // Service are not allowed to persist the transaction

        // Assert
        deletedNote.Should()
            .BeEquivalentTo(initialNote);

        await Assert.ThrowsAsync<NotFoundResourceException>(
            async () => await _notesService.GetNoteAsync(initialNote.Id));

        _context.ChangeTracker
            .Entries()
            .Should()
            .BeEmpty();
    }
}
