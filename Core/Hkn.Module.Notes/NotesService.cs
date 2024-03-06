using AutoMapper;
using Hkn.Application.Common;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Domain.Modules.Notes.Entities;
using Hkn.Domain.Modules.Notes.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hkn.Module.Notes;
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

        _ = await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<Note>(entity);
    }
    // TODO TASK : mise à jour automatique de la ModificationDate pour toutes les actions ci dessous
    // TODO TASK : vérifier que la personne voulant modifier la note est son auteure ou une personne ayant des droits pour
    public async Task<Note> UpdateNoteStatutAsync(Note note, NoteStatut nouveauStatut, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Notes.FirstAsync(q => q.Id == note.Id);

        if (entity.Statut == NoteStatutEnum.Brouillon && !entity.EstSupprime)
        {
            // Pour l'instant je considère uniquement le cas brouillon => publication
            NoteStatutEnum statutEnum = _mapper.Map<NoteStatutEnum>(nouveauStatut);

            entity.Statut = statutEnum;
            entity.PublicationDate = DateTime.Now;
            _ = await _context.SaveChangesAsync(cancellationToken);
        } else
        {
            throw new ArgumentException(
                "Cette note a déjà été publiée ou a été supprimée.");
        }
        
        return _mapper.Map<Note>(entity);
    }

    public async Task<Note> UpdateNoteAsync(Note note, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Notes.FirstAsync(q => q.Id == note.Id);

        if (!entity.EstSupprime)
        {
            entity.Commentaire = note.Commentaire;
            entity.Criticite = (NoteCriticiteEnum)note.Criticite;
            entity.Visibilite = (NoteVisibiliteEnum)note.Visibilite;

            _ = await _context.SaveChangesAsync(cancellationToken);
        }
        else
        {
            throw new ArgumentException(
                "Cette note a été supprimée.");
        }

        return _mapper.Map<Note>(entity);
    }

    public async Task<Note> DeleteNoteAsync(Note note, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Notes.FirstAsync(q => q.Id == note.Id);
        if (!entity.EstSupprime)
        {
            //entity.Statut = NoteStatutEnum.Supprime;
            entity.EstSupprime = true;
            entity.SuppressionDate = DateTime.Now;

            _ = await _context.SaveChangesAsync(cancellationToken);
        }
        else
        {
            throw new ArgumentException(
                "Cette note a déjà été supprimée.");
        }
        return _mapper.Map<Note>(entity);
    }
    // TODO TASK : ajouter les restrictions selon les droits
    public async Task<Note> RestoreNoteAsync(Note note, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Notes.FirstAsync(q => q.Id == note.Id);
        if (!entity.EstSupprime)
        {
            throw new ArgumentException(
                "Cette note n'a pas été supprimée.");
        }
        else
        {
            //entity.Statut = NoteStatutEnum.Supprime;
            entity.EstSupprime = false;
            entity.SuppressionDate = null;

            _ = await _context.SaveChangesAsync(cancellationToken);
        }
        return _mapper.Map<Note>(entity);
    }

    public async Task<List<Note>> GetNotesAsync(Filtre filtre, CancellationToken cancellationToken = default)
    {   
        var liste =  await _context.Notes
            .Where(x => filtre.Id != null ? x.Id == filtre.Id : true)
            .Where(x => filtre.ExterneId != null ? x.ExterneId == filtre.ExterneId : true)
            .Where(x => (filtre.InclureSupprime == null || filtre.InclureSupprime == false) ? x.EstSupprime == false : true)
            .Where(x => filtre.Statut != null ? x.Statut == (NoteStatutEnum) filtre.Statut : true)
            .Where(x => filtre.Criticite != null ? x.Criticite == (NoteCriticiteEnum)filtre.Criticite : true)
            .Where(x => filtre.Visibilite != null ? x.Visibilite == (NoteVisibiliteEnum)filtre.Visibilite : true)
            .Where(x => filtre.Commentaire != null ? x.Commentaire != null ? x.Commentaire.ToLower().Contains(filtre.Commentaire.ToLower()) : false : true)
            .Where(x => filtre.CreationDate != null ? x.CreationDate.Date == filtre.CreationDate.Value.Date : true)
            .Where(x => filtre.ModificationDate != null ? x.ModificationDate.HasValue ? x.ModificationDate.Value.Date == filtre.ModificationDate.Value.Date : false : true)
            .Where(x => filtre.SuppressionDate != null ? x.SuppressionDate.HasValue ? x.SuppressionDate.Value.Date == filtre.SuppressionDate.Value.Date : false : true)
            .Where(x => filtre.PublicationDate != null ? x.PublicationDate.HasValue ? x.PublicationDate.Value.Date == filtre.PublicationDate.Value.Date : false : true)
            // On met pour l'instant l'intervalle uniquement sur la date de publication
            .Where(x => filtre.IntervalleDateDebut != null ? x.PublicationDate >= filtre.IntervalleDateDebut : true)
            .Where(x => filtre.IntervalleDateFin != null ? x.PublicationDate <= filtre.IntervalleDateFin : true)
            .ToListAsync();

        return _mapper.Map<List<Note>>(liste);
    }
}
