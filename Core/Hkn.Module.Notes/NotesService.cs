using AutoMapper;
using Hkn.Application.Common;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Features;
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
    //TODO TASK : déplacer la mise à jour de ModificationDate
    public async Task<Note> CreateNoteAsync(CreerNoteCommand noteCommand, CancellationToken cancellationToken = default)
    {
        Note nouvelleNote = new Note() { Statut = (NoteStatut)noteCommand.Statut, Criticite = (NoteCriticite)noteCommand.Criticite, Visibilite = (NoteVisibilite)noteCommand.Visibilite, Commentaire = noteCommand.Commentaire };
        
        NoteEntity entity = _mapper.Map<NoteEntity>(nouvelleNote);
        if (nouvelleNote.Statut == NoteStatut.Publie)
        {
            entity.PublicationDate = DateTime.Now;
        }
        entity.ModificationDate= DateTime.Now;
        _ = await _context.Notes.AddAsync(entity, cancellationToken);

        _ = await _context.SaveChangesAsync(cancellationToken);
        
        return _mapper.Map<Note>(entity);
    }
    // TODO TASK : mise à jour automatique de la ModificationDate pour toutes les actions ci dessous
    // TODO TASK : vérifier que la personne voulant modifier la note est son auteure ou une personne ayant des droits pour
    public async Task<Note> UpdateNoteAsync(Note note, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Notes.FirstAsync(q => q.Id == note.Id);

        if (!entity.EstSupprime)
        {
            entity.Commentaire = note.Commentaire;
            entity.Criticite = (NoteCriticiteEnum)note.Criticite;
            entity.Visibilite = (NoteVisibiliteEnum)note.Visibilite;       
            if (entity.Statut == NoteStatutEnum.Brouillon && note.Statut == NoteStatut.Publie)
            {
                entity.PublicationDate = DateTime.Now;
            }
            entity.Statut = (NoteStatutEnum)note.Statut;
            entity.ModificationDate = DateTime.Now;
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
            entity.ModificationDate = DateTime.Now;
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
            entity.ModificationDate = DateTime.Now;
            _ = await _context.SaveChangesAsync(cancellationToken);
        }
        return _mapper.Map<Note>(entity);
    }

    public async Task<List<Note>> FilterNotesAsync(Filtre filtre, CancellationToken cancellationToken = default)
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
            .Where(x => filtre.IntervalleDateDebut != null ? x.PublicationDate.HasValue ? x.PublicationDate.Value.Date >= filtre.IntervalleDateDebut.Value.Date : false : true)
            .Where(x => filtre.IntervalleDateFin != null ? x.PublicationDate.HasValue ? x.PublicationDate.Value.Date <= filtre.IntervalleDateFin.Value.Date : false : true)
            .ToListAsync();

        return _mapper.Map<List<Note>>(liste);
    }
}
