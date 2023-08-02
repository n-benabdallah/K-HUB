using AutoMapper;
using FluentValidation;
using Hkn.Application.Common;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Core.Authorization;
using Hkn.Core.Exceptions;
using Hkn.Domain.Notes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace Hkn.Module.Notes.Services;

public class NotesService : INotesService
{
    private readonly ILogger<NotesService> _logger;
    private readonly IAuthorizationService _authorizationService;

    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;

    public NotesService(
        ILogger<NotesService> logger,
        IAuthorizationService authorizationService,
        IHokenDbContext context,
        IMapper mapper)
    {
        _logger = logger;
        _authorizationService = authorizationService;
        _context = context;
        _mapper = mapper;
    }

    public async Task<Note> CreateNoteAsync(ClaimsPrincipal principal, Note note, CancellationToken cancellationToken = default)
    {
        //_validator.ValidateAndThrow(note);

        AuthorizationResult authorizeResult = await _authorizationService
            .AuthorizeAsync(principal, note, NoteResourcePolicies.Create);

        if (!authorizeResult.Succeeded)
            throw new UnauthorizedAccessResourceException();

        NoteEntity entity = _mapper.Map<NoteEntity>(note);

        _ = await _context.Notes.AddAsync(entity, cancellationToken);
        //_ = await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<Note>(entity);
    }

    public async Task<Note> DeleteNoteAsync(ClaimsPrincipal principal, Guid id, CancellationToken cancellationToken = default)
    {
        NoteEntity? entity = await _context.Notes
            .AsNoTracking()
            .Where(x => x.Id == id)
            .SingleOrDefaultAsync(cancellationToken);

        if (entity is null)
            throw new NotFoundResourceException(id);

        Note note = _mapper.Map<Note>(entity);

        AuthorizationResult authorizeResult = await _authorizationService
            .AuthorizeAsync(principal, note, NoteResourcePolicies.Delete);

        if (!authorizeResult.Succeeded)
            throw new UnauthorizedAccessResourceException();

        _ = _context.Notes.Remove(entity);
        _ = await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<Note>(entity);
    }

    public async Task<Note> GetNoteAsync(ClaimsPrincipal principal, Guid id, CancellationToken cancellationToken = default)
    {
        NoteEntity? entity = await _context.Notes
            .AsNoTracking()
            .Where(x => x.Id == id)
            .SingleOrDefaultAsync(cancellationToken);

        if (entity == null)
            throw new NotFoundResourceException(id);

        Note note = _mapper.Map<Note>(entity);

        AuthorizationResult authorizeResult = await _authorizationService
            .AuthorizeAsync(principal, note, NoteResourcePolicies.Read);

        if (!authorizeResult.Succeeded)
            throw new UnauthorizedAccessResourceException();

        return note;
    }

    public async Task<IEnumerable<Note>> GetNotesAsync(
        ClaimsPrincipal principal,
        bool includeCreatedBy = false,
        CancellationToken cancellationToken = default)
    {
        IQueryable<NoteEntity> query = _context.Notes
            .OrderByDescending(x => x.CreatedAt);

        if (includeCreatedBy)
        {
            _ = query.Include(x => x.CreatedBy);
        }

        IEnumerable<NoteEntity> entities = await query
            .AsNoTracking()
            .ToListAsync();

        List<Note> authorizedNotes = new();

        foreach (Note note in _mapper.Map<List<Note>>(entities))
        {
            AuthorizationResult authorizeResult = await _authorizationService
                .AuthorizeAsync(principal, note, NoteResourcePolicies.Read);

            if (authorizeResult.Succeeded)
                authorizedNotes.Add(note);
        }

        return authorizedNotes;
    }

    public async Task<IEnumerable<Note>> GetNotesByRelatedAsync(
        ClaimsPrincipal principal,
        Guid id,
        bool includeCreatedBy = false,
        CancellationToken cancellationToken = default)
    {
        IQueryable<NoteEntity> query = _context.Notes
            .Where(x => x.Related == id)
            .OrderByDescending(x => x.CreatedAt);

        if (includeCreatedBy)
        {
            query = query.Include(x => x.CreatedBy);
        }

        IEnumerable<NoteEntity> entities = await query
            .AsNoTracking()
            .ToListAsync();

        List<Note> authorizedNotes = new();

        foreach (Note note in _mapper.Map<List<Note>>(entities))
        {
            AuthorizationResult authorizeResult = await _authorizationService
                .AuthorizeAsync(principal, note, NoteResourcePolicies.Read);

            if (authorizeResult.Succeeded)
                authorizedNotes.Add(note);
        }

        return authorizedNotes;
    }

    public async Task<Note> UpdateNoteAsync(ClaimsPrincipal principal, Note note, CancellationToken cancellationToken = default)
    {
        // Test de transaction
        //await using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction = await _context.DatabaseFacade.BeginTransactionAsync(cancellationToken);

        try
        {
            NoteEntity? entity = await _context.Notes
                .Where(x => x.Id == note.Id)
                .SingleOrDefaultAsync(cancellationToken);

            if (entity == null)
                throw new NotFoundResourceException(note.Id);

            AuthorizationResult authorizeResult = await _authorizationService
                .AuthorizeAsync(principal, note, NoteResourcePolicies.Read);

            if (!authorizeResult.Succeeded)
                throw new UnauthorizedAccessResourceException();

            _ = _mapper.Map(note, entity);
            _ = await _context.SaveChangesAsync(cancellationToken);

            //await transaction.CommitAsync(cancellationToken);

            return _mapper.Map<Note>(source: entity);
        }
        catch (Exception)
        {
            //transaction.Rollback();

            return null;
        }
    }
}
