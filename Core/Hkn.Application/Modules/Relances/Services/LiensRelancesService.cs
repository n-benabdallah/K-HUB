using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Relances.Enums;
using Hkn.Application.Modules.Relances.Interfaces;
using Hkn.Application.Modules.Relances.Models;
using Hkn.Domain.Application.LienRelances.Entities;
using Hkn.Domain.Application.LienRelances.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hkn.Application.Modules.Relances.Services;
public class LiensRelancesService : ILiensRelancesService
{
    private readonly ILogger<LiensRelancesService> _logger;
    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;
    private readonly IRelancesService _relancesService;

    public LiensRelancesService(
        ILogger<LiensRelancesService> logger,
        IHokenDbContext context,
        IMapper mapper,
        IRelancesService relancesService)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
        _relancesService = relancesService;
    }

    public async Task<LienRelance> CreateLienRelanceAsync(LienRelance lien, CancellationToken cancellationToken = default)
    {
        try
        {
            LienRelanceEntity entity = _mapper.Map<LienRelanceEntity>(lien);
            _ = await _context.LiensRelances.AddAsync(entity, cancellationToken);

            return _mapper.Map<LienRelance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création du lien de relance.", ex);
        }
    }

    public async Task<LienRelance> UpdateLienRelanceAsync(LienRelance lien, CancellationToken cancellationToken = default)
    {
        try
        {
            LienRelanceEntity? entity = await _context.LiensRelances.FindAsync([lien.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette relance n'existe pas.");
            }

            _ = _mapper.Map(lien, entity);

            return _mapper.Map<LienRelance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour du lien de relance.", ex);
        }
    }

    public async Task<LienRelance> GetLienRelanceIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            LienRelanceEntity? entity = await _context.LiensRelances.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette relance n'existe pas.");
            }

            return _mapper.Map<LienRelance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération du lien de relance.", ex);
        }
    }

    public async Task<LienRelance> GetLienRelanceExterneIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            LienRelanceEntity? entity = await _context.LiensRelances.FirstOrDefaultAsync(q => q.ModuleId == id, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette relance n'existe pas.");
            }

            return _mapper.Map<LienRelance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération du lien de relance.", ex);
        }
    }

    public async Task<List<LienRelance>> FilterLiensRelancesAsync(LienRelanceFiltre? filtre, CancellationToken cancellationToken = default)
    {
        try
        {
            List<LienRelanceEntity> liste = await _context.LiensRelances.ToListAsync();

            if (filtre != null)
            {
                if (filtre.CoucheMetierId != null)
                    liste = liste.Where(x => x.CoucheMetierId == filtre.CoucheMetierId).ToList();
                if (filtre.CoucheMetier != null)
                    liste = liste.Where(x => x.CoucheMetier == _mapper.Map<LienRelanceCoucheMetierEnum>(filtre.CoucheMetier)).ToList();
                if (filtre.SuppressionToken != null)
                    liste = liste.Where(x => x.SuppressionToken == filtre.SuppressionToken).ToList();
            }

            List<LienRelance> liens = _mapper.Map<List<LienRelance>>(liste);

            // lister relances
            IEnumerable<Guid> ids = liens.Select(l => l.Id);

            List<Relance> relances = await _relancesService.ListRelancesIdAsync(ids, cancellationToken);

            // TODO : vérifier si meilleure option que le foreach (pour les très grands nombres de données)
            // https://medium.com/@musheikh47/optimized-looping-in-c-d7a96f74d55a
            // Parallel.ForEach(liens,l => l.Relance = relances.FirstOrDefault(t => t.Id == l.Id));
            liens.ForEach(l => l.Relance = relances.FirstOrDefault(t => t.Id == l.Id));

            liens = FiltrerLiensAvecRelances(liens, filtre?.RelanceFiltre, cancellationToken);

            return liens;
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du filtrage des liens de relances par un filtre de lien.", ex);
        }
    }

    public List<LienRelance> FiltrerLiensAvecRelances(List<LienRelance> liens, RelanceFiltre? filtre, CancellationToken cancellationToken = default)
    {
        try
        {
            if (filtre != null)
            {
                if (filtre.Statut != null)
                    liens = liens.Where(x => x.Relance?.Statut == _mapper.Map<RelanceStatut>(filtre.Statut)).ToList();
                if (filtre.Type != null)
                    liens = liens.Where(x => x.Relance?.Type == _mapper.Map<RelanceType>(filtre.Type)).ToList();
                if (filtre.Frequence != null)
                    liens = liens.Where(x => x.Relance?.Frequence == _mapper.Map<RelanceFrequence>(filtre.Frequence)).ToList();
                if (filtre.Methode != null)
                    liens = liens.Where(x => x.Relance?.Methode == _mapper.Map<RelanceMethode>(filtre.Methode)).ToList();
                if (filtre.InclureSupprime is null or false)
                    liens = liens.Where(x => x.EstSupprime == false).ToList();
                if (filtre.CreationDate != null)
                    liens = liens.Where(x => x.CreationDate.Date == filtre.CreationDate.Value.Date).ToList();
                if (filtre.ModificationDate != null)
                    liens = liens.Where(x => x.ModificationDate.Date == filtre.ModificationDate.Value.Date).ToList();
                if (filtre.SuppressionDate != null)
                    liens = liens.Where(x => x.SuppressionDate.HasValue && x.SuppressionDate.Value.Date == filtre.SuppressionDate.Value.Date).ToList();
                if (filtre.DebutDate != null)
                    liens = liens.Where(x => x.Relance?.DebutDate.Date == filtre.DebutDate.Value.Date).ToList();
                if (filtre.FinDate != null)
                    liens = liens.Where(x => x.Relance?.FinDate.Date == filtre.FinDate.Value.Date).ToList();
            }

            return liens;
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du filtrage des liens de relances par un filtre de relance.", ex);
        }
    }

    public List<LienRelance> GetLiensRelancesCoucheMetier(Guid idCoucheMetier, LienRelanceCoucheMetier coucheMetier, CancellationToken cancellationToken)
    {
        try
        {
            List<LienRelanceEntity> listeEntity = _context.LiensRelances
            .Where(x => x.CoucheMetierId == idCoucheMetier)
            .Where(x => x.CoucheMetier == _mapper.Map<LienRelanceCoucheMetierEnum>(coucheMetier))
            .ToList();

            return _mapper.Map<List<LienRelance>>(listeEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération des liens de relances en fonction de la couche métier associée.", ex);
        }
    }

    public async Task<LienRelance> DeleteLienRelanceAsync(LienRelance LienRelance, Guid suppressionToken, CancellationToken cancellationToken = default)
    {
        try
        {
            LienRelanceEntity? lienEntity = await _context.LiensRelances.FindAsync([LienRelance.Id], cancellationToken: cancellationToken);

            if (lienEntity == null)
            {
                throw new ArgumentException(
                    "Ce lien de relance n'existe pas.");
            }

            if (lienEntity.EstSupprime)
            {
                throw new ArgumentException(
                    "Ce lien de relance a déjà été supprimée.");
            }

            lienEntity.SuppressionToken = suppressionToken;

            _ = _context.LiensRelances.Remove(lienEntity);

            return _mapper.Map<LienRelance>(lienEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression du lien de la relance.", ex);
        }
    }
}
