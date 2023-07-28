using AutoMapper;
using FluentValidation;
using Hkn.Core.Authorization;
using Hkn.Core.Exceptions;
using Hkn.Domain;
using Hkn.Domain.Notes;
using Hkn.Module.Notes.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Module.Notes.Services
{
    public class NotesService : INotesServices
    {
        private readonly ILogger<NotesService> _logger;
        private readonly IAuthorizationService _authorizationService;

        private readonly HokenDbContext _context;
        private readonly IValidator<Note> _validator;
        private readonly IMapper _mapper;

        public NotesService(
            ILogger<NotesService> logger,
            IAuthorizationService authorizationService,
            HokenDbContext context,
            IValidator<Note> validator,
            IMapper mapper) 
        {
            _logger = logger;
            _authorizationService = authorizationService;
            _context = context;
            _validator = validator;
            _mapper = mapper;
        }

        public async Task<Note> CreateNoteAsync(ClaimsPrincipal principal, Note note, CancellationToken cancellationToken = default)
        {
            _validator.ValidateAndThrow(note);

            var authorizeResult = await _authorizationService
                .AuthorizeAsync(principal, note, NoteResourcePolicies.Create);

            if (!authorizeResult.Succeeded) throw new UnauthorizedAccessResourceException();

            var entity = _mapper.Map<NoteEntity>(note);

            await _context.Notes.AddAsync(entity, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return _mapper.Map<Note>(entity);
        }

        public async Task<Note> DeleteNoteAsync(ClaimsPrincipal principal, Guid id, CancellationToken cancellationToken = default)
        {
            NoteEntity? entity = await _context.Notes
                .AsNoTracking()
                .Where(x => x.Id == id)
                .SingleOrDefaultAsync(cancellationToken);

            if (entity is null) throw new NotFoundResourceException();

            Note note = _mapper.Map<Note>(entity);

            var authorizeResult = await _authorizationService
                .AuthorizeAsync(principal, note, NoteResourcePolicies.Delete);

            if (!authorizeResult.Succeeded) throw new UnauthorizedAccessResourceException();

            _context.Notes.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return _mapper.Map<Note>(entity);
        }

        public async Task<Note> GetNoteAsync(ClaimsPrincipal principal, Guid id, CancellationToken cancellationToken = default)
        {
            NoteEntity? entity = await _context.Notes
                .AsNoTracking()
                .Where(x => x.Id == id)
                .SingleOrDefaultAsync(cancellationToken);

            if (entity == null) throw new NotFoundResourceException();

            Note note = _mapper.Map<Note>(entity);

            var authorizeResult = await _authorizationService
                .AuthorizeAsync(principal, note, NoteResourcePolicies.Read);

            if (!authorizeResult.Succeeded) throw new UnauthorizedAccessResourceException();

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
                query.Include(x => x.CreatedBy);
            }

            IEnumerable<NoteEntity> entities = await query
                .AsNoTracking()
                .ToListAsync();

            List<Note> authorizedNotes = new();

            foreach (Note note in _mapper.Map<List<Note>>(entities))
            {
                var authorizeResult = await _authorizationService
                    .AuthorizeAsync(principal, note, NoteResourcePolicies.Read);

                if(authorizeResult.Succeeded) authorizedNotes.Add(note);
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
                var authorizeResult = await _authorizationService
                    .AuthorizeAsync(principal, note, NoteResourcePolicies.Read);

                if (authorizeResult.Succeeded) authorizedNotes.Add(note);
            }

            return authorizedNotes;
        }

        public async Task<Note> UpdateNoteAsync(ClaimsPrincipal principal, Note note, CancellationToken cancellationToken = default)
        {
            NoteEntity? entity = await _context.Notes
                .Where(x => x.Id == note.Id)
                .SingleOrDefaultAsync(cancellationToken);

            if (entity == null) throw new NotFoundResourceException();

            var authorizeResult = await _authorizationService
                .AuthorizeAsync(principal, note, NoteResourcePolicies.Read);

            if (!authorizeResult.Succeeded) throw new UnauthorizedAccessResourceException();

            _mapper.Map(note, entity);
            await _context.SaveChangesAsync(cancellationToken);

            return _mapper.Map<Note>(entity);
        }
    }
}
