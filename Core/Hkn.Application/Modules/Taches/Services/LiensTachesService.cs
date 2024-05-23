using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Taches.Enums;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Domain.Application.LienTaches.Entities;
using Hkn.Domain.Application.LienTaches.Enums;
using Hkn.Domain.Modules.Taches.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hkn.Application.Modules.Taches.Services;
public class LiensTachesService : ILiensTachesService
{
    private readonly ILogger<LiensTachesService> _logger;

    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;
    private readonly ITachesService _tachesService;

    public LiensTachesService(
        ILogger<LiensTachesService> logger,
        IHokenDbContext context,
        IMapper mapper,
        ITachesService tachesService)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
        _tachesService = tachesService;
    }

    public async Task<LienTache> CreateLienTacheAsync(LienTache lien, CancellationToken cancellationToken)
    {
        try
        {
            LienTacheEntity entity = _mapper.Map<LienTacheEntity>(lien);
            _ = await _context.LiensTaches.AddAsync(entity, cancellationToken);

            return _mapper.Map<LienTache>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création du lien de tâche.", ex);
        }
    }

    public async Task<LienTache> UpdateLienTacheAsync(LienTache lien, CancellationToken cancellationToken = default)
    {
        try
        {
            LienTacheEntity? entity = await _context.LiensTaches.FindAsync([lien.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette tache n'existe pas.");
            }

            _ = _mapper.Map(lien, entity);

            return _mapper.Map<LienTache>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour du lien de tâche.", ex);
        }
    }

    public async Task<LienTache> DeleteLienTacheAsync(LienTache tache, Guid suppressionToken, CancellationToken cancellationToken = default)
    {
        try
        {
            LienTacheEntity? lienEntity = await _context.LiensTaches.FindAsync([tache.Id], cancellationToken: cancellationToken);

            if (lienEntity == null)
            {
                throw new ArgumentException(
                    "Cette tache n'existe pas.");
            }

            if (lienEntity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette tache a déjà été supprimée.");
            }

            lienEntity.SuppressionToken = suppressionToken;

            _ = _context.LiensTaches.Remove(lienEntity);

            return _mapper.Map<LienTache>(lienEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression de la tâche.", ex);
        }
    }

    public async Task<LienTache> RestoreLienTacheAsync(LienTache tache, CancellationToken cancellationToken = default)
    {
        try
        {
            LienTacheEntity? lienEntity = await _context.LiensTaches.FindAsync([tache.Id], cancellationToken: cancellationToken);

            if (lienEntity == null)
            {
                throw new ArgumentException(
                    "Cette tache n'existe pas.");
            }

            if (!lienEntity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette tache n'a pas été supprimée.");
            }

            //if (suppressionToken == null || lienEntity.SuppressionToken == suppressionToken)
            lienEntity.EstSupprime = false;
            lienEntity.SuppressionDate = null;
            lienEntity.SuppressionToken = null;

            return _mapper.Map<LienTache>(lienEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la restitution de la tâche.", ex);
        }
    }

    public async Task<LienTache> GetLienTacheIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            LienTacheEntity? entity = await _context.LiensTaches.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette tache n'existe pas.");
            }

            return _mapper.Map<LienTache>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération du lien de tâche.", ex);
        }
    }

    public async Task<List<LienTache>> FilterLiensTachesAsync(LienTacheFiltre? filtre, CancellationToken cancellationToken = default)
    {
        try
        {
            List<LienTacheEntity> liste = await _context.LiensTaches.ToListAsync();

            if (filtre != null)
            {
                if (filtre.CreateurId != null)
                    liste = liste.Where(x => x.CreationUserId == filtre.CreateurId).ToList();
                if (filtre.CoucheMetierId != null)
                    liste = liste.Where(x => x.CoucheMetierId == filtre.CoucheMetierId).ToList();
                if (filtre.CoucheMetier != null)
                    liste = liste.Where(x => x.CoucheMetier == _mapper.Map<LienTacheCoucheMetierEnum>(filtre.CoucheMetier)).ToList();
            }

            List<LienTache> liens = _mapper.Map<List<LienTache>>(liste);

            // lister taches
            IEnumerable<Guid> ids = liens.Select(l => l.Id);

            List<Tache> taches = await _tachesService.ListTachesApplicationIdAsync(ids, cancellationToken);

            // TODO : vérifier si meilleure option que le foreach (pour les très grands nombres de données)
            liens.ForEach(l => l.Tache = taches.FirstOrDefault(t => t.Id == l.Id));

            liens = FiltrerLiensAvecTaches(liens, filtre?.TacheFiltre, cancellationToken);

            return liens;
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du filtrage des liens de tâches par un filtre de lien.", ex);
        }
    }

    public List<LienTache> FiltrerLiensAvecTaches(List<LienTache> liens, TacheFiltre? filtre, CancellationToken cancellationToken = default)
    {
        try
        {
            if (filtre != null)
            {
                if (filtre.Statut != null)
                    liens = liens.Where(x => x.Tache?.Statut == _mapper.Map<TacheStatut>(filtre.Statut)).ToList();
                if (filtre.Criticite != null)
                    liens = liens.Where(x => x.Tache?.Criticite == _mapper.Map<TacheCriticite>(filtre.Criticite)).ToList();
                if (filtre.Type != null)
                    liens = liens.Where(x => x.Tache?.Type == _mapper.Map<TacheType>(filtre.Type)).ToList();
                if (filtre.Categorie != null)
                    liens = liens.Where(x => x.Tache?.Categorie == _mapper.Map<TacheCategorie>(filtre.Categorie)).ToList();
                if (filtre.Titre != null)
                    liens = liens.Where(x => x.Tache?.Titre != null && x.Tache.Titre.Contains(filtre.Titre, StringComparison.CurrentCultureIgnoreCase)).ToList();
                if (filtre.PersonneAffecteeId != null)
                    liens = liens.Where(x => x.Tache?.PersonneAffecteeId != null && x.Tache.PersonneAffecteeId == filtre.PersonneAffecteeId).ToList();
                if (filtre.InclureSupprime is null or false)
                    liens = liens.Where(x => x.EstSupprime == false).ToList();
                if (filtre.SuppressionDate != null)
                    liens = liens.Where(x => x.SuppressionDate.HasValue && x.SuppressionDate.Value.Date == filtre.SuppressionDate.Value.Date).ToList();
                if (filtre.PublicationDate != null)
                    liens = liens.Where(x => x.Tache?.PublicationDate?.Date == filtre.PublicationDate.Value.Date).ToList();
                if (filtre.AffectationDate != null)
                    liens = liens.Where(x => x.Tache?.AffectationDate?.Date == filtre.AffectationDate.Value.Date).ToList();
                if (filtre.IntervalleDateDebut != null)
                    liens = liens.Where(x => x.Tache?.PublicationDate?.Date >= filtre.IntervalleDateDebut.Value.Date).ToList();
                if (filtre.IntervalleDateFin != null)
                    liens = liens.Where(x => x.Tache?.PublicationDate?.Date <= filtre.IntervalleDateFin.Value.Date).ToList();
                if (filtre.DebutTraitementDate != null)
                    liens = liens.Where(x => x.Tache?.DebutTraitementDate?.Date >= filtre.DebutTraitementDate.Value.Date).ToList();
                if (filtre.FinTraitementDate != null)
                    liens = liens.Where(x => x.Tache?.FinTraitementDate?.Date <= filtre.FinTraitementDate.Value.Date).ToList();
            }

            return liens;
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du filtrage des liens de tâches par un filtre de tâche.", ex);
        }
    }

    public async Task<Guid?> GetLienTacheSuppressionTokenAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            LienTacheEntity? entity = await _context.LiensTaches.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette tache n'existe pas.");
            }

            return entity.SuppressionToken;
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération du token de suppression du lien tâche.", ex);
        }
    }
}

