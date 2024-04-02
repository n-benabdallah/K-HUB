using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Domain.Modules.Taches.Entities;
using Hkn.Domain.Modules.Taches.Enums;
using Hkn.Application.Modules.Taches.Enums;
using Hkn.Domain.Application.LienTaches.Entities;

namespace Hkn.Module.Taches.Services;
public class TachesService : ITachesService
{
    private readonly ILogger<TachesService> _logger;
    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;
    public TachesService(
        ILogger<TachesService> logger,
        IHokenDbContext context,
        IMapper mapper)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
    }

    public async Task<Tache> CreateTacheAsync(Tache tache, CancellationToken cancellationToken = default)
    {
        try
        {
            TacheEntity entity = _mapper.Map<TacheEntity>(tache);
            _ = await _context.Taches.AddAsync(entity, cancellationToken);

            return _mapper.Map<Tache>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création de la tâche.", ex);
        }
    }

    public async Task<Tache> UpdateTacheAsync(Tache tache, CancellationToken cancellationToken = default)
    {
        try
        {
            TacheEntity? entity = await _context.Taches.FindAsync([tache.ModuleId], cancellationToken: cancellationToken);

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

            if (tache.Titre is null or "")
            {
                throw new ArgumentException(
                    "Une tâche doit avoir un titre.");
            }

            if (tache.Statut == TacheStatut.Brouillon && entity.Statut != TacheStatutEnum.Brouillon)
            {
                throw new ArgumentException("On ne peut pas repasser une tâche en brouillon.");
            }

            if (tache.Statut == TacheStatut.Publie && entity.Statut != TacheStatutEnum.Brouillon)
            {
                throw new ArgumentException("On ne peut pas republier une tâche déjà publiée.");
            }

            // TODO : mettre l'intelligence dans les commandes
            if (entity.PublicationDate == null && tache.Statut != TacheStatut.Brouillon)
            {
                tache.PublicationDate = DateTime.Now;
            }

            if (entity.DebutTraitementDate == null &&
                (tache.Statut == TacheStatut.EnCours ||
                 tache.Statut == TacheStatut.EnAttente ||
                 tache.Statut == TacheStatut.Termine))
            {
                tache.DebutTraitementDate = DateTime.Now;
            }

            if (entity.FinTraitementDate == null && tache.Statut == TacheStatut.Termine)
            {
                tache.FinTraitementDate = DateTime.Now;
            }

            _ = _mapper.Map(tache, entity);

            return _mapper.Map<Tache>(tache);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour de la tâche.", ex);
        }
    }

    public async Task<Tache> GetTacheIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            TacheEntity? entity = await _context.Taches.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette tache n'existe pas.");
            }

            return _mapper.Map<Tache>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de la tâche par son Id.", ex);
        }
    }

    public async Task<Tache> GetTacheApplicationIdAsync(Guid applicationId, CancellationToken cancellationToken = default)
    {
        try
        {
            TacheEntity? entity = await _context.Taches.FirstOrDefaultAsync(q => q.ApplicationId == applicationId, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette tache n'existe pas.");
            }

            return _mapper.Map<Tache>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de la tâche par son Id Externe.", ex);
        }
    }

    public async Task<Tache> DeleteTacheAsync(Tache tache, CancellationToken cancellationToken = default)
    {
        try
        {
            TacheEntity? tacheEntity = await _context.Taches.FindAsync([tache.ModuleId], cancellationToken: cancellationToken);
            // Ne pas gérer la suppresion du lien ici
            LienTacheEntity? lienEntity = await _context.LiensTaches.FindAsync([tache.Id], cancellationToken: cancellationToken);

            if (tacheEntity == null || lienEntity == null)
            {
                throw new ArgumentException(
                    "Cette tache n'existe pas.");
            }

            if (tacheEntity.EstSupprime || lienEntity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette tache a déjà été supprimée.");
            }

            _ = _context.Taches.Remove(tacheEntity);
            _ = _context.LiensTaches.Remove(lienEntity);

            return _mapper.Map<Tache>(tacheEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression de la tâche.", ex);
        }
    }

    public async Task<Tache> RestoreTacheAsync(Tache tache, CancellationToken cancellationToken = default)
    {
        try
        {
            TacheEntity? tacheEntity = await _context.Taches.FindAsync([tache.ModuleId], cancellationToken: cancellationToken);
            // Ne pas gérer la restauration du lien ici
            LienTacheEntity? lienEntity = await _context.LiensTaches.FindAsync([tache.Id], cancellationToken: cancellationToken);

            if (tacheEntity == null || lienEntity == null)
            {
                throw new ArgumentException(
                    "Cette tache n'existe pas.");
            }

            if (!tacheEntity.EstSupprime || !lienEntity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette tache n'a pas été supprimée.");
            }

            tacheEntity.EstSupprime = false;
            tacheEntity.SuppressionDate = null;

            lienEntity.EstSupprime = false;
            lienEntity.SuppressionDate = null;

            return _mapper.Map<Tache>(tacheEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la restitution de la tâche.", ex);
        }
    }

    public async Task<List<Tache>> FilterTachesAsync(TacheFiltre? filtre, CancellationToken cancellationToken = default)
    {
        try
        {
            List<TacheEntity> liste = await _context.Taches.ToListAsync();

            if (filtre != null)
            {
                if (filtre.InclureSupprime is null or false)
                    liste = liste.Where(x => x.EstSupprime == false).ToList();
                if (filtre.Statut != null)
                    liste = liste.Where(x => x.Statut == _mapper.Map<TacheStatutEnum>(filtre.Statut)).ToList();
                if (filtre.Criticite != null)
                    liste = liste.Where(x => x.Criticite == _mapper.Map<TacheCriticiteEnum>(filtre.Criticite)).ToList();
                if (filtre.Type != null)
                    liste = liste.Where(x => x.Type == _mapper.Map<TacheTypeEnum>(filtre.Type)).ToList();
                if (filtre.Categorie != null)
                    liste = liste.Where(x => x.Categorie == _mapper.Map<TacheCategorieEnum>(filtre.Categorie)).ToList();
                if (filtre.Titre != null)
                    liste = liste.Where(x => x.Titre != null && x.Titre.Contains(filtre.Titre, StringComparison.CurrentCultureIgnoreCase)).ToList();
                if (filtre.PersonneAffecteeId != null)
                    liste = liste.Where(x => x.PersonneAffecteeId != null && x.PersonneAffecteeId == filtre.PersonneAffecteeId).ToList();
                if (filtre.PublicationDate != null)
                    liste = liste.Where(x => x.PublicationDate.HasValue && x.PublicationDate.Value.Date == filtre.PublicationDate.Value.Date).ToList();
                if (filtre.AffectationDate != null)
                    liste = liste.Where(x => x.AffectationDate.HasValue && x.AffectationDate.Value.Date == filtre.AffectationDate.Value.Date).ToList();
                if (filtre.SuppressionDate != null)
                    liste = liste.Where(x => x.SuppressionDate.HasValue && x.SuppressionDate.Value.Date == filtre.SuppressionDate.Value.Date).ToList();
                if (filtre.IntervalleDateDebut != null)
                    liste = liste.Where(x => x.PublicationDate.HasValue && x.PublicationDate.Value.Date >= filtre.IntervalleDateDebut.Value.Date).ToList();
                if (filtre.IntervalleDateFin != null)
                    liste = liste.Where(x => x.PublicationDate.HasValue && x.PublicationDate.Value.Date <= filtre.IntervalleDateFin.Value.Date).ToList();
                if (filtre.DebutTraitementDate != null)
                    liste = liste.Where(x => x.DebutTraitementDate.HasValue && x.DebutTraitementDate.Value.Date >= filtre.DebutTraitementDate.Value.Date).ToList();
                if (filtre.FinTraitementDate != null)
                    liste = liste.Where(x => x.FinTraitementDate.HasValue && x.FinTraitementDate.Value.Date <= filtre.FinTraitementDate.Value.Date).ToList();
            }

            return _mapper.Map<List<Tache>>(liste);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du filtrage des tâches.", ex);
        }
    }

    public async Task<List<Tache>> ListTachesApplicationIdAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default)
    {
        try
        {
            List<TacheEntity> liste = await _context.Taches.Where(i => ids.Contains(i.ApplicationId)).ToListAsync();
            return _mapper.Map<List<Tache>>(liste);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de la liste de tâches à partir de leur Id.", ex);
        }
    }
}

