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
            NoteStatutEnum statutEnum = _mapper.Map<NoteStatutEnum>(nouveauStatut);

            entity.Statut = statutEnum;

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

}
