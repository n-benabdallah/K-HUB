using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Hkn.Domain.Application.LienNotes.Entities;
using Hkn.Domain.Application.LienNotes.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hkn.Application.Modules.Notes.Services;
public class LiensNotesService : ILiensNotesService
{
    private readonly ILogger<LiensNotesService> _logger;

    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;
    private readonly INotesService _notesService;
    public LiensNotesService(
        ILogger<LiensNotesService> logger,
        IHokenDbContext context,
        IMapper mapper,
        INotesService notesService)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
        _notesService = notesService;
    }

    public async Task<LienNote> CreateLienNoteAsync(LienNote lien, CancellationToken cancellationToken = default)
    {
        try
        {
            LienNoteEntity entity = _mapper.Map<LienNoteEntity>(lien);
            _ = await _context.LiensNotes.AddAsync(entity, cancellationToken);

            return _mapper.Map<LienNote>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création du lien de note.", ex);
        }
    }

    public async Task<LienNote> UpdateLienNoteAsync(LienNote lien, CancellationToken cancellationToken = default)
    {
        try
        {
            LienNoteEntity? entity = await _context.LiensNotes.FindAsync([lien.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette note n'existe pas.");
            }

            _ = _mapper.Map(lien, entity);

            return _mapper.Map<LienNote>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour du lien de note.", ex);
        }
    }

    public async Task<LienNote> DeleteLienNoteAsync(Guid lienNoteId, Guid suppressionToken, CancellationToken cancellationToken = default)
    {
        try
        {
            LienNoteEntity? lienEntity = await _context.LiensNotes.FindAsync([lienNoteId], cancellationToken: cancellationToken);

            if (lienEntity == null)
            {
                throw new ArgumentException(
                    "Cette note n'existe pas.");
            }

            if (lienEntity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette note a déjà été supprimée.");
            }

            lienEntity.SuppressionToken = suppressionToken;

            _ = _context.LiensNotes.Remove(lienEntity);

            return _mapper.Map<LienNote>(lienEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression du lien de la note.", ex);
        }
    }

    public async Task<LienNote> RestoreLienNoteAsync(Guid noteId, CancellationToken cancellationToken = default)
    {
        try
        {
            LienNoteEntity? lienEntity = await _context.LiensNotes.FindAsync([noteId], cancellationToken: cancellationToken);

            if (lienEntity == null)
            {
                throw new ArgumentException(
                    "Cette note n'existe pas.");
            }

            if (!lienEntity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette note n'a pas été supprimée.");
            }

            lienEntity.EstSupprime = false;
            lienEntity.SuppressionDate = null;
            lienEntity.SuppressionToken = null;

            return _mapper.Map<LienNote>(lienEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la restitution de la note.", ex);
        }
    }

    public async Task<LienNote> GetLienNoteByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            LienNoteEntity? entity = await _context.LiensNotes.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette note n'existe pas.");
            }

            return _mapper.Map<LienNote>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération du lien de note.", ex);
        }
    }

    public async Task<List<LienNote>> FilterLiensNotesAsync(LienNoteFiltre filtre, CancellationToken cancellationToken = default)
    {
        try
        {
            IQueryable<LienNoteEntity> query = _context.LiensNotes.Where(x => true);

            if (filtre.SuppressionToken != null)
                query = query.Where(x => x.SuppressionToken == filtre.SuppressionToken);
            if (filtre.CoucheMetierId != null)
                query = query.Where(x => x.CoucheMetierId == filtre.CoucheMetierId);
            if (filtre.CoucheMetier != null)
                query = query.Where(x => x.CoucheMetier == _mapper.Map<LienNoteCoucheMetierEnum>(filtre.CoucheMetier));
            if (filtre.CreateurId != null)
                query = query.Where(x => x.CreationUserId == filtre.CreateurId);

            List<LienNote> liens = _mapper.Map<List<LienNote>>(await query.ToListAsync());
            //List<LienNote> liens = _mapper.Map<List<LienNote>>(await query);

            // lister notes
            IEnumerable<Guid> ids = liens.Select(l => l.Id);

            List<Note> notes = await _notesService.ListNotesByIdsAsync(ids, cancellationToken);
            //IQueryable<Note> notes = await _notesService.ListNotesByIdsAsync(ids, cancellationToken);

            // TODO : vérifier si meilleure option que le foreach (pour les très grands nombres de données)
            // https://medium.com/@musheikh47/optimized-looping-in-c-d7a96f74d55a
            // Parallel.ForEach(liens,l => l.Note = notes.FirstOrDefault(t => t.Id == l.Id));
            //query.Join(notes, outer => outer.Id, inner => inner.Id, (outer, inner) => _mapper.Map<LienNote>(outer).Note = inner);
            liens.ForEach(l => l.Note = notes.FirstOrDefault(t => t.Id == l.Id));

            liens = FiltrerLiensAvecNotes(liens, filtre.NoteFiltre, cancellationToken);

            return liens;
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du filtrage des liens de notes par un filtre de lien.", ex);
        }
    }

    private List<LienNote> FiltrerLiensAvecNotes(List<LienNote> liens, NoteFiltre? filtre, CancellationToken cancellationToken = default)
    {
        try
        {
            if (filtre != null) 
            { 
                if (filtre.InclureSupprime is null or false)
                    liens = liens.Where(x => x.EstSupprime == false).ToList();
                if (filtre.Statut != null)
                    liens = liens.Where(x => x.Note?.Statut == _mapper.Map<NoteStatut>(filtre.Statut)).ToList();
                if (filtre.Criticite != null)
                    liens = liens.Where(x => x.Note?.Criticite == _mapper.Map<NoteCriticite>(filtre.Criticite)).ToList();
                if (filtre.Visibilite != null)
                    liens = liens.Where(x => x.Note?.Visibilite == _mapper.Map<NoteVisibilite>(filtre.Visibilite)).ToList();
                if (filtre.CreationDate != null)
                    liens = liens.Where(x => x.CreationDate.Date == filtre.CreationDate.Value.Date).ToList();
                if (filtre.ModificationDate != null)
                    liens = liens.Where(x => x.ModificationDate.Date == filtre.ModificationDate.Value.Date).ToList();
                if (filtre.SuppressionDate != null)
                    liens = liens.Where(x => x.SuppressionDate.HasValue && x.SuppressionDate.Value.Date == filtre.SuppressionDate.Value.Date).ToList();
                if (filtre.PublicationDate != null)
                    liens = liens.Where(x => x.Note?.PublicationDate?.Date == filtre.PublicationDate.Value.Date).ToList();
                if (filtre.IntervalleDateDebut != null)
                    liens = liens.Where(x => x.Note?.PublicationDate?.Date >= filtre.IntervalleDateDebut.Value.Date).ToList();
                if (filtre.IntervalleDateFin != null)
                    liens = liens.Where(x => x.Note?.PublicationDate?.Date <= filtre.IntervalleDateFin.Value.Date).ToList();
                if (filtre.Commentaire != null)
                    liens = liens.Where(x => x.Note?.Commentaire != null && x.Note.Commentaire.Contains(filtre.Commentaire)).ToList();
            }

            return liens;
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du filtrage des liens de notes par un filtre de note.", ex);
        }
    }

    public async Task<List<LienNote>> GetLiensNotesByCoucheMetierAsync(Guid idCoucheMetier, LienNoteCoucheMetier coucheMetier, CancellationToken cancellationToken)
    {
        try
        {
            List<LienNoteEntity> lienNoteEntityListe = await _context.LiensNotes
            .Where(x => x.CoucheMetierId == idCoucheMetier && x.CoucheMetier == _mapper.Map<LienNoteCoucheMetierEnum>(coucheMetier))
            .ToListAsync();

            List<LienNote>  lienNoteListe = _mapper.Map<List<LienNote>>(lienNoteEntityListe);

            foreach (LienNote lienNote in lienNoteListe)
            {
                lienNote.Note = await _notesService.GetNoteByIdAsync(lienNote.ModuleId, cancellationToken);
            }

            return lienNoteListe;
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération des liens de notes en fonction de la couche métier associée.", ex);
        }
    }
}

