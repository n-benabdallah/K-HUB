using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Taches.Enums;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Domain.Modules.Taches.Entities;
using Hkn.Domain.Modules.Taches.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hkn.Application.Modules.Taches.Services;
public class LiaisonsTachesService : ILiaisonsTachesService
{
    private readonly ILogger<LiaisonsTachesService> _logger;

    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;
    private readonly ITachesService _tachesService;

    public LiaisonsTachesService(
        ILogger<LiaisonsTachesService> logger,
        IHokenDbContext context,
        IMapper mapper,
        ITachesService tachesService)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
        _tachesService = tachesService;
    }

    public async Task<LiaisonTache> CreateLiaisonTacheAsync(LiaisonTache liaison, CancellationToken cancellationToken)
    {
        try
        {
            LiaisonTacheEntity entity = _mapper.Map<LiaisonTacheEntity>(liaison);
            _ = await _context.LiaisonsTaches.AddAsync(entity, cancellationToken);

            return _mapper.Map<LiaisonTache>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création de la liaison de tâche.", ex);
        }
    }

    public async Task<LiaisonTache> UpdateLiaisonTacheAsync(LiaisonTache liaison, CancellationToken cancellationToken = default)
    {
        try
        {
            LiaisonTacheEntity? entity = await _context.LiaisonsTaches.FindAsync([liaison.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette tache n'existe pas.");
            }

            _ = _mapper.Map(liaison, entity);

            return _mapper.Map<LiaisonTache>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour de la liaison de tâche.", ex);
        }
    }

    public async Task<LiaisonTache> GetLiaisonTacheIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            LiaisonTacheEntity? entity = await _context.LiaisonsTaches.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette tache n'existe pas.");
            }

            return _mapper.Map<LiaisonTache>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de la liaison de tâche.", ex);
        }
    }

    public async Task<List<LiaisonTache>> FilterLiaisonsTachesAsync(LiaisonTacheFiltre filtre, CancellationToken cancellationToken = default)
    {
        if (filtre == null)
        {
            throw new ArgumentException(
                "Aucun filtre n'est appliqué.");
        }
        try
        {
            List<LiaisonTacheEntity> liste = await _context.LiaisonsTaches.ToListAsync();

            if (filtre.CreateurId != null)
                liste = liste.Where(x => x.CreateurId == filtre.CreateurId).ToList();
            if (filtre.CoucheMetierId != null)
                liste = liste.Where(x => x.CoucheMetierId == filtre.CoucheMetierId).ToList();
            if (filtre.CoucheMetier != null)
                liste = liste.Where(x => x.CoucheMetier == _mapper.Map<LiaisonTacheCoucheMetierEnum>(filtre.CoucheMetier)).ToList();


            List<LiaisonTache> liaisons = _mapper.Map<List<LiaisonTache>>(liste);

            // lister taches
            IEnumerable<Guid> ids = liaisons.Select(l => l.Id);

            List<Tache> taches = await _tachesService.ListTachesIdAsync(ids, cancellationToken);

            // TODO : vérifier si meilleure option que le foreach (pour les très grands nombres de données)
            liaisons.ForEach(l => l.Tache = taches.FirstOrDefault(t => t.Id == l.Id));

            return liaisons;
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du filtrage des liaisons de tâches par un filtre de liaison.", ex);
        }
    }

    public List<LiaisonTache> FiltrerLiaisonsAvecTaches(List<LiaisonTache> liaisons, TacheFiltre? filtre, CancellationToken cancellationToken = default)
    {
        if (filtre == null)
        {
            throw new ArgumentException(
                "Aucun filtre n'est appliqué.");
        }
        try
        {
            if (filtre?.Statut != null)
                liaisons = liaisons.Where(x => x.Tache?.Statut == _mapper.Map<TacheStatut>(filtre.Statut)).ToList();
            if (filtre?.Criticite != null)
                liaisons = liaisons.Where(x => x.Tache?.Criticite == _mapper.Map<TacheCriticite>(filtre.Criticite)).ToList();
            if (filtre?.Type != null)
                liaisons = liaisons.Where(x => x.Tache?.Type == _mapper.Map<TacheType>(filtre.Type)).ToList();
            if (filtre?.Categorie != null)
                liaisons = liaisons.Where(x => x.Tache?.Categorie == _mapper.Map<TacheCategorie>(filtre.Categorie)).ToList();
            if (filtre?.Titre != null)
                liaisons = liaisons.Where(x => x.Tache?.Titre != null && x.Tache.Titre.Contains(filtre.Titre, StringComparison.CurrentCultureIgnoreCase)).ToList();
            if (filtre?.PersonneAffecteeId != null)
                liaisons = liaisons.Where(x => x.Tache?.PersonneAffecteeId != null && x.Tache.PersonneAffecteeId == filtre.PersonneAffecteeId).ToList();
            if (filtre?.InclureSupprime == null || filtre.InclureSupprime == false)
                liaisons = liaisons.Where(x => x.EstSupprime == false).ToList();
            if (filtre?.SuppressionDate != null)
                liaisons = liaisons.Where(x => x.SuppressionDate.HasValue && x.SuppressionDate.Value.Date == filtre.SuppressionDate.Value.Date).ToList();
            if (filtre?.PublicationDate != null)
                liaisons = liaisons.Where(x => x.Tache?.PublicationDate?.Date == filtre.PublicationDate.Value.Date).ToList();
            if (filtre?.AffectationDate != null)
                liaisons = liaisons.Where(x => x.Tache?.AffectationDate?.Date == filtre.AffectationDate.Value.Date).ToList();
            if (filtre?.IntervalleDateDebut != null)
                liaisons = liaisons.Where(x => x.Tache?.PublicationDate?.Date >= filtre.IntervalleDateDebut.Value.Date).ToList();
            if (filtre?.IntervalleDateFin != null)
                liaisons = liaisons.Where(x => x.Tache?.PublicationDate?.Date <= filtre.IntervalleDateFin.Value.Date).ToList();
            if (filtre?.DebutTraitementDate != null)
                liaisons = liaisons.Where(x => x.Tache?.DebutTraitementDate?.Date >= filtre.DebutTraitementDate.Value.Date).ToList();
            if (filtre?.FinTraitementDate != null)
                liaisons = liaisons.Where(x => x.Tache?.FinTraitementDate?.Date <= filtre.FinTraitementDate.Value.Date).ToList();

            return _mapper.Map<List<LiaisonTache>>(liaisons);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du filtrage des liaisons de tâches par un filtre de tâche.", ex);
        }
    }
}

