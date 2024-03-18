using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.LiaisonsNotes.Enums;
using Hkn.Application.Modules.LiaisonsNotes.Interfaces;
using Hkn.Application.Modules.LiaisonsNotes.Models;
using Hkn.Application.Modules.LiaisonsNotes.Notes.Enums;
using Hkn.Application.Modules.LiaisonsNotes.Notes.Interfaces;
using Hkn.Application.Modules.LiaisonsNotes.Notes.Models;
using Hkn.Domain.Modules.LiaisonsNotes.Entities;
using Hkn.Domain.Modules.LiaisonsNotes.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hkn.Application.Modules.LiaisonsNotes.Services;
public class LiaisonsNotesService : ILiaisonsNotesService
{
    private readonly ILogger<LiaisonsNotesService> _logger;

    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;
    private readonly INotesService _notesService;
    public LiaisonsNotesService(
        ILogger<LiaisonsNotesService> logger,
        IHokenDbContext context,
        IMapper mapper,
        INotesService notesService)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
        _notesService = notesService;
    }

    public async Task<LiaisonNote> CreateLiaisonNoteAsync(LiaisonNote liaison, CancellationToken cancellationToken = default)
    {
        LiaisonNoteEntity entity = _mapper.Map<LiaisonNoteEntity>(liaison);
        _ = await _context.LiaisonsNotes.AddAsync(entity, cancellationToken);

        return _mapper.Map<LiaisonNote>(entity);
    }

    public async Task<LiaisonNote> UpdateLiaisonNoteAsync(LiaisonNote liaison, CancellationToken cancellationToken = default)
    {
        LiaisonNoteEntity? entity = await _context.LiaisonsNotes.FindAsync([liaison.Id], cancellationToken: cancellationToken);

        if (entity == null)
        {
            throw new ArgumentException(
                "Cette note n'existe pas.");
        }

        _ = _mapper.Map(liaison, entity);

        return _mapper.Map<LiaisonNote>(entity);
    }

    public async Task<LiaisonNote> GetLiaisonNoteIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        LiaisonNoteEntity? entity = await _context.LiaisonsNotes.FindAsync([id], cancellationToken: cancellationToken);

        if (entity == null)
        {
            throw new ArgumentException(
                "Cette note n'existe pas.");
        }

        return _mapper.Map<LiaisonNote>(entity);
    }

    public async Task<List<LiaisonNote>> FilterLiaisonsNotesAsync(LiaisonNoteFiltre filtre, CancellationToken cancellationToken = default)
    {
        if (filtre == null)
        {
            throw new ArgumentException(
                "Aucun filtre n'est appliqué.");
        }

        List<LiaisonNoteEntity> liste = await _context.LiaisonsNotes.ToListAsync();
        if (filtre.UtilisateurId != null)
            liste = liste.Where(x => x.UtilisateurId == filtre.UtilisateurId).ToList();
        if (filtre.CoucheMetierId != null)
            liste = liste.Where(x => x.CoucheMetierId == filtre.CoucheMetierId).ToList();
        if (filtre.CoucheMetier != null)
            liste = liste.Where(x => x.CoucheMetier == _mapper.Map<LiaisonNoteCoucheMetierEnum>(filtre.CoucheMetier)).ToList();


        List<LiaisonNote> liaisons = _mapper.Map<List<LiaisonNote>>(liste);

        // lister notes
        IEnumerable<Guid> ids = liaisons.Select(l => l.Id);

        List<Note> notes = await _notesService.ListNotesIdAsync(ids, cancellationToken);

        // TODO : vérifier si meilleure option que le foreach (pour les très grands nombres de données)
        liaisons.ForEach(l => l.Note = notes.FirstOrDefault(t => t.Id == l.Id));

        return _mapper.Map<List<LiaisonNote>>(liaisons);
    }

    public List<LiaisonNote> FiltrerLiaisonsAvecNotes(List<LiaisonNote> liaisons, NoteFiltre? filtre, CancellationToken cancellationToken = default)
    {
        if (filtre?.Statut != null)
            liaisons = liaisons.Where(x => x.Note?.Statut == _mapper.Map<NoteStatut>(filtre.Statut)).ToList();
        if (filtre?.Criticite != null)
            liaisons = liaisons.Where(x => x.Note?.Criticite == _mapper.Map<NoteCriticite>(filtre.Criticite)).ToList();
        if (filtre?.Visibilite != null)
            liaisons = liaisons.Where(x => x.Note?.Visibilite == _mapper.Map<NoteVisibilite>(filtre.Visibilite)).ToList();
        if (filtre?.Commentaire != null)
            liaisons = liaisons.Where(x => x.Note?.Commentaire != null && x.Note.Commentaire.Contains(filtre.Commentaire, StringComparison.CurrentCultureIgnoreCase)).ToList();
        if (filtre?.InclureSupprime == null || filtre.InclureSupprime == false)
            liaisons = liaisons.Where(x => x.EstSupprime == false).ToList();
        if (filtre?.CreationDate != null)
            liaisons = liaisons.Where(x => x.CreationDate.Date == filtre.CreationDate.Value.Date).ToList();
        if (filtre?.ModificationDate != null)
            liaisons = liaisons.Where(x => x.ModificationDate.Date == filtre.ModificationDate.Value.Date).ToList();
        if (filtre?.SuppressionDate != null)
            liaisons = liaisons.Where(x => x.SuppressionDate.HasValue && x.SuppressionDate.Value.Date == filtre.SuppressionDate.Value.Date).ToList();
        if (filtre?.PublicationDate != null)
            liaisons = liaisons.Where(x => x.Note?.PublicationDate?.Date == filtre.PublicationDate.Value.Date).ToList();
        if (filtre?.IntervalleDateDebut != null)
            liaisons = liaisons.Where(x => x.Note?.PublicationDate?.Date >= filtre.IntervalleDateDebut.Value.Date).ToList();
        if (filtre?.IntervalleDateFin != null)
            liaisons = liaisons.Where(x => x.Note?.PublicationDate?.Date <= filtre.IntervalleDateFin.Value.Date).ToList();

        return _mapper.Map<List<LiaisonNote>>(liaisons);
    }

    public List<LiaisonNote> GetLiaisonsNotesCoucheMetier(Guid idCoucheMetier, LiaisonNoteCoucheMetier coucheMetier, CancellationToken cancellationToken)
    {
        List<LiaisonNoteEntity> liste = _context.LiaisonsNotes
            .Where(x => x.CoucheMetierId == idCoucheMetier)
            .Where(x => x.CoucheMetier == _mapper.Map<LiaisonNoteCoucheMetierEnum>(coucheMetier))
            .ToList();

        return _mapper.Map<List<LiaisonNote>>(liste);
    }
}

