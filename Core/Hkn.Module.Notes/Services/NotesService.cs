using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Domain.Modules.Notes.Entities;
using Hkn.Domain.Modules.Notes.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hkn.Module.Notes.Services;
public class NotesService : INotesService
{
    private readonly ILogger<NotesService> _logger;
    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;

    public NotesService(
        ILogger<NotesService> logger,
        IHokenDbContext context,
        IMapper mapper)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
    }
    public async Task<Note> CreateNoteAsync(Note note, CancellationToken cancellationToken = default)
    {
        try
        {
            NoteEntity entity = _mapper.Map<NoteEntity>(note);
            _ = await _context.Notes.AddAsync(entity, cancellationToken);

            return _mapper.Map<Note>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création de la note.", ex);
        }
    }

    public async Task<Note> UpdateNoteAsync(Note note, CancellationToken cancellationToken = default)
    {
        try
        {
            NoteEntity? entity = await _context.Notes.FindAsync([note.ModuleId], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette note n'existe pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette note a été supprimée.");
            }

            if (note.Statut == NoteStatut.Brouillon && entity.Statut == NoteStatutEnum.Publie)
            {
                throw new ArgumentException(
                    "On ne peut pas repasser une note en brouillon.");
            }

            if (note.Statut == NoteStatut.Publie && note.PublicationDate == null)
            {
                note.PublicationDate = entity.PublicationDate;
            }     

            _ = _mapper.Map(note, entity);

            return _mapper.Map<Note>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour de la note.", ex);
        }
    }

    public async Task<Note> DeleteNoteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            NoteEntity? noteEntity = await _context.Notes.FindAsync([id], cancellationToken: cancellationToken);

            if (noteEntity == null)
            {
                throw new ArgumentException(
                    "Cette note n'existe pas.");
            }

            if (noteEntity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette note a déjà été supprimée.");
            }

            _ = _context.Notes.Remove(noteEntity);

            return _mapper.Map<Note>(noteEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression de la note.", ex);
        }
    }

    public async Task<Note> RestoreNoteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            NoteEntity? noteEntity = await _context.Notes.FindAsync([id], cancellationToken: cancellationToken);

            if (noteEntity == null)
            {
                throw new ArgumentException(
                    "Cette note n'existe pas.");
            }

            if (!noteEntity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette note n'a pas été supprimée.");
            }

            noteEntity.EstSupprime = false;
            noteEntity.SuppressionDate = null;

            return _mapper.Map<Note>(noteEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la restitution de la note.", ex);
        }
    }

    public async Task<Note> GetNoteByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            NoteEntity? entity = await _context.Notes.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette note n'existe pas.");
            }

            return _mapper.Map<Note>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de la note par son Id.", ex);
        }
    }

    public async Task<Note> GetNoteByApplicationIdAsync(Guid applicationId, CancellationToken cancellationToken = default)
    {
        try
        {
            NoteEntity? entity = await _context.Notes.FirstOrDefaultAsync(q => q.ApplicationId == applicationId, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette note n'existe pas.");
            }

            return _mapper.Map<Note>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de la note par son Id Externe.", ex);
        }
    }

    public async Task<List<Note>> FilterNotesAsync(NoteFiltre filtre, CancellationToken cancellationToken = default)
    {
        try
        {
            IQueryable<NoteEntity> query = _context.Notes.Where(x => true);

            if (filtre.InclureSupprime is null or false)
                query = query.Where(x => x.EstSupprime == false);
            if (filtre.Statut != null)
                query = query.Where(x => x.Statut == _mapper.Map<NoteStatutEnum>(filtre.Statut));
            if (filtre.Criticite != null)
                query = query.Where(x => x.Criticite == _mapper.Map<NoteCriticiteEnum>(filtre.Criticite));
            if (filtre.Visibilite != null)
                query = query.Where(x => x.Visibilite == _mapper.Map<NoteVisibiliteEnum>(filtre.Visibilite));
            if (filtre.CreationDate != null)
                query = query.Where(x => x.CreationDate.Date == filtre.CreationDate.Value.Date);
            if (filtre.ModificationDate != null)
                query = query.Where(x => x.ModificationDate.Date == filtre.ModificationDate.Value.Date);
            if (filtre.SuppressionDate != null)
                query = query.Where(x => x.SuppressionDate.HasValue && x.SuppressionDate.Value.Date == filtre.SuppressionDate.Value.Date);
            if (filtre.PublicationDate != null)
                query = query.Where(x => x.PublicationDate.HasValue && x.PublicationDate.Value.Date == filtre.PublicationDate.Value.Date);
            if (filtre.IntervalleDateDebut != null)
                query = query.Where(x => x.PublicationDate.HasValue && x.PublicationDate.Value.Date >= filtre.IntervalleDateDebut.Value.Date);
            if (filtre.IntervalleDateFin != null)
                query = query.Where(x => x.PublicationDate.HasValue && x.PublicationDate.Value.Date <= filtre.IntervalleDateFin.Value.Date);
            if (filtre.Commentaire != null)
                query = query.Where(x => x.Commentaire != null && EF.Functions.Like(x.Commentaire, $"%{filtre.Commentaire}%"));

            List<NoteEntity> listeEntity = await query.ToListAsync();

            return _mapper.Map<List<Note>>(listeEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du filtrage des notes.", ex);
        }        
    }

    public async Task<List<Note>> ListNotesByIdsAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default)
    {
        try
        {
            List<NoteEntity> listeEntity = await _context.Notes.Where(i => ids.Contains(i.ApplicationId)).ToListAsync();
            //IQueryable<NoteEntity> listeEntity = _context.Notes.Where(i => ids.Contains(i.ApplicationId));
            return _mapper.Map<List<Note>>(listeEntity);
            //return listeEntity;
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de la liste de notes à partir de leur Id.", ex);
        }
    }
}
