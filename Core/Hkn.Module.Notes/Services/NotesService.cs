using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Domain.Application.LiaisonsNotes.Entities;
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
        NoteEntity entity = _mapper.Map<NoteEntity>(note);

        _ = await _context.Notes.AddAsync(entity, cancellationToken);

        //_ = await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<Note>(entity);
    }

    // TODO TASK : vérifier que la personne voulant modifier la note est son auteure ou une personne ayant des droits pour
    public async Task<Note> UpdateNoteAsync(Note note, CancellationToken cancellationToken = default)
    {
        NoteEntity? entity = await _context.Notes.FindAsync([note.ExterneId], cancellationToken: cancellationToken);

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

        _ = _mapper.Map(note, entity);

        _ = await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<Note>(entity);
    }

    public async Task<Note> DeleteNoteAsync(Note note, CancellationToken cancellationToken = default)
    {
        NoteEntity? noteEntity = await _context.Notes.FindAsync([note.ExterneId], cancellationToken: cancellationToken);
        LiaisonNoteEntity? liaisonEntity = await _context.LiaisonsNotes.FindAsync([note.Id], cancellationToken: cancellationToken);

        if (noteEntity == null || liaisonEntity == null)
        {
            throw new ArgumentException(
                "Cette note n'existe pas.");
        }

        if (noteEntity.EstSupprime || liaisonEntity.EstSupprime)
        {
            throw new ArgumentException(
                "Cette note a déjà été supprimée.");
        }

        _ = _context.Notes.Remove(noteEntity);
        _ = _context.LiaisonsNotes.Remove(liaisonEntity);

        //_ = await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<Note>(noteEntity);
    }

    // TODO TASK : ajouter les restrictions selon les droits
    public async Task<Note> RestoreNoteAsync(Note note, CancellationToken cancellationToken = default)
    {
        NoteEntity? noteEntity = await _context.Notes.FindAsync([note.ExterneId], cancellationToken: cancellationToken);
        LiaisonNoteEntity? liaisonEntity = await _context.LiaisonsNotes.FindAsync([note.Id], cancellationToken: cancellationToken);

        if (noteEntity == null || liaisonEntity == null)
        {
            throw new ArgumentException(
                "Cette note n'existe pas.");
        }

        if (!noteEntity.EstSupprime || !liaisonEntity.EstSupprime)
        {
            throw new ArgumentException(
                "Cette note n'a pas été supprimée.");
        }

        noteEntity.EstSupprime = false;
        noteEntity.SuppressionDate = null;

        liaisonEntity.EstSupprime = false;
        liaisonEntity.SuppressionDate = null;

        _ = await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<Note>(noteEntity);
    }

    public async Task<Note> GetNoteIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        NoteEntity? entity = await _context.Notes.FindAsync([id], cancellationToken: cancellationToken);

        if (entity == null)
        {
            throw new ArgumentException(
                "Cette note n'existe pas.");
        }

        return _mapper.Map<Note>(entity);
    }

    public async Task<Note> GetNoteExterneIdAsync(Guid externeId, CancellationToken cancellationToken = default)
    {
        NoteEntity? entity = await _context.Notes.FirstOrDefaultAsync(q => q.ApplicationId == externeId, cancellationToken: cancellationToken);

        if (entity == null)
        {
            throw new ArgumentException(
                "Cette note n'existe pas.");
        }

        return _mapper.Map<Note>(entity);
    }

    public async Task<List<Note>> FilterNotesAsync(NoteFiltre filtre, CancellationToken cancellationToken = default)
    {
        if (filtre == null)
        {
            throw new ArgumentException(
                "Aucun filtre n'est appliqué.");
        }

        List<NoteEntity> liste = await _context.Notes
            .Where(x => filtre.InclureSupprime == null || filtre.InclureSupprime == false ? x.EstSupprime == false : true)
            .Where(x => filtre.Statut != null ? x.Statut == _mapper.Map<NoteStatutEnum>(filtre.Statut) : true)
            .Where(x => filtre.Criticite != null ? x.Criticite == _mapper.Map<NoteCriticiteEnum>(filtre.Criticite) : true)
            .Where(x => filtre.Visibilite != null ? x.Visibilite == _mapper.Map<NoteVisibiliteEnum>(filtre.Visibilite) : true)
            .Where(x => filtre.Commentaire != null ? x.Commentaire != null ? x.Commentaire.ToLower().Contains(filtre.Commentaire.ToLower()) : false : true)
            .Where(x => filtre.CreationDate != null ? x.CreationDate.Date == filtre.CreationDate.Value.Date : true)
            .Where(x => filtre.ModificationDate != null ? x.ModificationDate.Date == filtre.ModificationDate.Value.Date : true)
            .Where(x => filtre.SuppressionDate != null ? x.SuppressionDate.HasValue ? x.SuppressionDate.Value.Date == filtre.SuppressionDate.Value.Date : false : true)
            .Where(x => filtre.PublicationDate != null ? x.PublicationDate.HasValue ? x.PublicationDate.Value.Date == filtre.PublicationDate.Value.Date : false : true)
            // On met pour l'instant l'intervalle uniquement sur la date de publication
            .Where(x => filtre.IntervalleDateDebut != null ? x.PublicationDate.HasValue ? x.PublicationDate.Value.Date >= filtre.IntervalleDateDebut.Value.Date : false : true)
            .Where(x => filtre.IntervalleDateFin != null ? x.PublicationDate.HasValue ? x.PublicationDate.Value.Date <= filtre.IntervalleDateFin.Value.Date : false : true)
            .ToListAsync();

        return _mapper.Map<List<Note>>(liste);
    }

    public async Task<List<Note>> ListNotesIdAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default)
    {
        List<NoteEntity> liste = await _context.Notes.Where(i => ids.Contains(i.ApplicationId)).ToListAsync();
        return _mapper.Map<List<Note>>(liste);
    }
}
