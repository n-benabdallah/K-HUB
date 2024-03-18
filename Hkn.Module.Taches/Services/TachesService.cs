using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Domain.Modules.Taches.Entities;
using Hkn.Domain.Modules.Taches.Enums;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Hkn.Application.Application.LiaisonsNotes.Interfaces;
using Hkn.Domain.Application.LiaisonsTaches.Entities;

namespace Hkn.Module.Taches.Services;
public class TachesService : ITachesService
{
    private readonly ILogger<TachesService> _logger;
    private readonly ILiaisonsNotesService _liaisonsNotesService;
    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;
    public TachesService(
        ILogger<TachesService> logger,
        IHokenDbContext context,
        IMapper mapper,
        ILiaisonsNotesService liaisonsNotesService)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
        _liaisonsNotesService = liaisonsNotesService;
    }

    public async Task<Tache> CreateTacheAsync(Tache tache, CancellationToken cancellationToken = default)
    {
        TacheEntity entity = _mapper.Map<TacheEntity>(tache);

        _ = await _context.Taches.AddAsync(entity, cancellationToken);

        _ = await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<Tache>(entity);
    }

    public async Task<Tache> UpdateTacheAsync(Tache tache, CancellationToken cancellationToken = default)
    {
        TacheEntity? entity = await _context.Taches.FindAsync([tache.ExterneId], cancellationToken: cancellationToken);

        if (entity == null)
        {
            throw new ArgumentException(
                "Cette tache n'existe pas.");
        }

        if (entity.EstSupprime)
        {
            throw new ArgumentException(
                "Cette tache a été supprimée.");
        }

        _ = _mapper.Map(tache, entity);

        _ = await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<Tache>(entity);
    }

    public async Task<Tache> GetTacheIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        TacheEntity? entity = await _context.Taches.FindAsync([id], cancellationToken: cancellationToken);

        if (entity == null)
        {
            throw new ArgumentException(
                "Cette tache n'existe pas.");
        }

        return _mapper.Map<Tache>(entity);
    }

    public async Task<Tache> GetTacheExterneIdAsync(Guid externeId, CancellationToken cancellationToken = default)
    {
        TacheEntity? entity = await _context.Taches.FirstOrDefaultAsync(q => q.ApplicationId == externeId, cancellationToken: cancellationToken);

        if (entity == null)
        {
            throw new ArgumentException(
                "Cette tache n'existe pas.");
        }

        return _mapper.Map<Tache>(entity);
    }

    public async Task<Tache> DeleteTacheAsync(Tache tache, CancellationToken cancellationToken = default)
    {
        TacheEntity? tacheEntity = await _context.Taches.FindAsync([tache.ExterneId], cancellationToken: cancellationToken);
        LiaisonTacheEntity? liaisonEntity = await _context.LiaisonsTaches.FindAsync([tache.Id], cancellationToken: cancellationToken);

        if (tacheEntity == null || liaisonEntity == null)
        {
            throw new ArgumentException(
                "Cette tache n'existe pas.");
        }

        if (tacheEntity.EstSupprime || liaisonEntity.EstSupprime)
        {
            throw new ArgumentException(
                "Cette tache a déjà été supprimée.");
        }

        _ = _context.Taches.Remove(tacheEntity);
        _ = _context.LiaisonsTaches.Remove(liaisonEntity);

        //_ = await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<Tache>(tacheEntity);
    }

    public async Task<Tache> RestoreTacheAsync(Tache tache, CancellationToken cancellationToken = default)
    {
        TacheEntity? tacheEntity = await _context.Taches.FindAsync([tache.ExterneId], cancellationToken: cancellationToken);
        LiaisonTacheEntity? liaisonEntity = await _context.LiaisonsTaches.FindAsync([tache.Id], cancellationToken: cancellationToken);

        if (tacheEntity == null || liaisonEntity == null)
        {
            throw new ArgumentException(
                "Cette tache n'existe pas.");
        }

        if (!tacheEntity.EstSupprime || !liaisonEntity.EstSupprime)
        {
            throw new ArgumentException(
                "Cette tache n'a pas été supprimée.");
        }

        tacheEntity.EstSupprime = false;
        tacheEntity.SuppressionDate = null;

        liaisonEntity.EstSupprime = false;
        liaisonEntity.SuppressionDate = null;

        _ = await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<Tache>(tacheEntity);
    }

    public async Task<List<Tache>> FilterTachesAsync(TacheFiltre filtre, CancellationToken cancellationToken = default)
    {
        if (filtre == null)
        {
            throw new ArgumentException(
                "Aucun filtre n'est appliqué.");
        }

        List<TacheEntity> liste = await _context.Taches
            .Where(x => filtre.InclureSupprime == null || filtre.InclureSupprime == false ? x.EstSupprime == false : true)
            .Where(x => filtre.Statut != null ? x.Statut == _mapper.Map<TacheStatutEnum>(filtre.Statut) : true)
            .Where(x => filtre.Criticite != null ? x.Criticite == _mapper.Map<TacheCriticiteEnum>(filtre.Criticite) : true)
            .Where(x => filtre.Type != null ? x.Type == _mapper.Map<TacheTypeEnum>(filtre.Type) : true)
            .Where(x => filtre.Categorie != null ? x.Categorie == _mapper.Map<TacheCategorieEnum>(filtre.Categorie) : true)
            .Where(x => filtre.Titre != null ? x.Titre != null ? x.Titre.ToLower().Contains(filtre.Titre.ToLower()) : false : true)
            .Where(x => filtre.PublicationDate != null ? x.PublicationDate.HasValue ? x.PublicationDate.Value.Date == filtre.PublicationDate.Value.Date : false : true)
            .Where(x => filtre.AffectationDate != null ? x.AffectationDate.HasValue ? x.AffectationDate.Value.Date == filtre.AffectationDate.Value.Date : false : true)
            .Where(x => filtre.SuppressionDate != null ? x.SuppressionDate.HasValue ? x.SuppressionDate.Value.Date == filtre.SuppressionDate.Value.Date : false : true)
            // On met pour l'instant l'intervalle uniquement sur la date de publication
            .Where(x => filtre.IntervalleDateDebut != null ? x.PublicationDate.HasValue ? x.PublicationDate.Value.Date >= filtre.IntervalleDateDebut.Value.Date : false : true)
            .Where(x => filtre.IntervalleDateFin != null ? x.PublicationDate.HasValue ? x.PublicationDate.Value.Date <= filtre.IntervalleDateFin.Value.Date : false : true)
            .Where(x => filtre.DebutTraitementDate != null ? x.DebutTraitementDate.HasValue ? x.DebutTraitementDate.Value.Date >= filtre.DebutTraitementDate.Value.Date : false : true)
            .Where(x => filtre.FinTraitementDate != null ? x.FinTraitementDate.HasValue ? x.FinTraitementDate.Value.Date <= filtre.FinTraitementDate.Value.Date : false : true)
            .ToListAsync();

        return _mapper.Map<List<Tache>>(liste);
    }

    public async Task<List<Tache>> ListTachesIdAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default)
    {
        List<TacheEntity> liste = await _context.Taches.Where(i => ids.Contains(i.ApplicationId)).ToListAsync();
        return _mapper.Map<List<Tache>>(liste);
    }
}

