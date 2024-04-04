using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Domain.Application.LienNotes.Entities;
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

    public async Task<Note> DeleteNoteAsync(Note note, CancellationToken cancellationToken = default)
    {
        try
        {
            NoteEntity? noteEntity = await _context.Notes.FindAsync([note.ModuleId], cancellationToken: cancellationToken);
            // Ne pas gérer la suppression du lien ici
            LienNoteEntity? lienEntity = await _context.LiensNotes.FindAsync([note.Id], cancellationToken: cancellationToken);

            if (noteEntity == null || lienEntity == null)
            {
                throw new ArgumentException(
                    "Cette note n'existe pas.");
            }

            if (noteEntity.EstSupprime || lienEntity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette note a déjà été supprimée.");
            }
            // TODO : créer une suppression de liens notes et déplacer ça là bas
            _ = _context.Notes.Remove(noteEntity);
            _ = _context.LiensNotes.Remove(lienEntity);

            return _mapper.Map<Note>(noteEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression de la note.", ex);
        }
    }

    public async Task<Note> RestoreNoteAsync(Note note, CancellationToken cancellationToken = default)
    {
        try
        {
            NoteEntity? noteEntity = await _context.Notes.FindAsync([note.ModuleId], cancellationToken: cancellationToken);
            // Ne pas gérer la restauration du lien ici
            LienNoteEntity? lienEntity = await _context.LiensNotes.FindAsync([note.Id], cancellationToken: cancellationToken);

            if (noteEntity == null || lienEntity == null)
            {
                throw new ArgumentException(
                    "Cette note n'existe pas.");
            }

            if (!noteEntity.EstSupprime || !lienEntity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette note n'a pas été supprimée.");
            }

            noteEntity.EstSupprime = false;
            noteEntity.SuppressionDate = null;

            lienEntity.EstSupprime = false;
            lienEntity.SuppressionDate = null;

            return _mapper.Map<Note>(noteEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la restitution de la note.", ex);
        }
    }

    public async Task<Note> GetNoteIdAsync(Guid id, CancellationToken cancellationToken = default)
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

    public async Task<Note> GetNoteApplicationIdAsync(Guid applicationId, CancellationToken cancellationToken = default)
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

    public async Task<List<Note>> FilterNotesAsync(NoteFiltre? filtre, CancellationToken cancellationToken = default)
    {
        try
        {
            List<NoteEntity> listeEntity = await _context.Notes.ToListAsync();

            if (filtre != null)
            {
                if (filtre.Statut != null)
                    listeEntity = listeEntity.Where(x => x.Statut == _mapper.Map<NoteStatutEnum>(filtre.Statut)).ToList();
                if (filtre.Criticite != null)
                    listeEntity = listeEntity.Where(x => x.Criticite == _mapper.Map<NoteCriticiteEnum>(filtre.Criticite)).ToList();
                if (filtre.Visibilite != null)
                    listeEntity = listeEntity.Where(x => x.Visibilite == _mapper.Map<NoteVisibiliteEnum>(filtre.Visibilite)).ToList();
                if (filtre.Commentaire != null)
                    listeEntity = listeEntity.Where(x => x.Commentaire != null && x.Commentaire.Contains(filtre.Commentaire, StringComparison.CurrentCultureIgnoreCase)).ToList();
                if (filtre.InclureSupprime is null or false)
                    listeEntity = listeEntity.Where(x => x.EstSupprime == false).ToList();
                if (filtre.CreationDate != null)
                    listeEntity = listeEntity.Where(x => x.CreationDate.Date == filtre.CreationDate.Value.Date).ToList();
                if (filtre.ModificationDate != null)
                    listeEntity = listeEntity.Where(x => x.ModificationDate.Date == filtre.ModificationDate.Value.Date).ToList();
                if (filtre.SuppressionDate != null)
                    listeEntity = listeEntity.Where(x => x.SuppressionDate.HasValue && x.SuppressionDate.Value.Date == filtre.SuppressionDate.Value.Date).ToList();
                if (filtre.PublicationDate != null)
                    listeEntity = listeEntity.Where(x => x.PublicationDate.HasValue && x.PublicationDate.Value.Date == filtre.PublicationDate.Value.Date).ToList();
                if (filtre.IntervalleDateDebut != null)
                    listeEntity = listeEntity.Where(x => x.PublicationDate.HasValue && x.PublicationDate.Value.Date >= filtre.IntervalleDateDebut.Value.Date).ToList();
                if (filtre.IntervalleDateFin != null)
                    listeEntity = listeEntity.Where(x => x.PublicationDate.HasValue && x.PublicationDate.Value.Date <= filtre.IntervalleDateFin.Value.Date).ToList();
            }

            return _mapper.Map<List<Note>>(listeEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du filtrage des notes.", ex);
        }        
    }

    public async Task<List<Note>> ListNotesIdAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default)
    {
        try
        {
            List<NoteEntity> listeEntity = await _context.Notes.Where(i => ids.Contains(i.ApplicationId)).ToListAsync();
            return _mapper.Map<List<Note>>(listeEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de la liste de notes à partir de leur Id.", ex);
        }
    }
}
