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
public class LiaisonsRelancesService : ILiaisonsRelancesService
{
    private readonly ILogger<LiaisonsRelancesService> _logger;
    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;
    private readonly IRelancesService _relancesService;

    public LiaisonsRelancesService(
        ILogger<LiaisonsRelancesService> logger,
        IHokenDbContext context,
        IMapper mapper,
        IRelancesService relancesService)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
        _relancesService = relancesService;
    }

    public async Task<LiaisonRelance> CreateLiaisonRelanceAsync(LiaisonRelance liaison, CancellationToken cancellationToken = default)
    {
        try
        {
            LiaisonRelanceEntity entity = _mapper.Map<LiaisonRelanceEntity>(liaison);
            _ = await _context.LiaisonsRelances.AddAsync(entity, cancellationToken);

            return _mapper.Map<LiaisonRelance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création de la liaison de relance.", ex);
        }
    }

    public async Task<LiaisonRelance> UpdateLiaisonRelanceAsync(LiaisonRelance liaison, CancellationToken cancellationToken = default)
    {
        try
        {
            LiaisonRelanceEntity? entity = await _context.LiaisonsRelances.FindAsync([liaison.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette relance n'existe pas.");
            }

            _ = _mapper.Map(liaison, entity);

            return _mapper.Map<LiaisonRelance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour de la liaison de relance.", ex);
        }
    }

    public async Task<LiaisonRelance> GetLiaisonRelanceIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            LiaisonRelanceEntity? entity = await _context.LiaisonsRelances.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette relance n'existe pas.");
            }

            return _mapper.Map<LiaisonRelance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de la liaison de relance.", ex);
        }
    }

    public async Task<LiaisonRelance> GetLiaisonRelanceExterneIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            LiaisonRelanceEntity? entity = await _context.LiaisonsRelances.FirstOrDefaultAsync(q => q.ExterneSystemeId == id, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette relance n'existe pas.");
            }

            return _mapper.Map<LiaisonRelance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de la liaison de relance.", ex);
        }
    }

    public async Task<List<LiaisonRelance>> FilterLiaisonsRelancesAsync(LiaisonRelanceFiltre? filtre, CancellationToken cancellationToken = default)
    {
        try
        {
            List<LiaisonRelanceEntity> liste = await _context.LiaisonsRelances.ToListAsync();

            if (filtre != null)
            {
                if (filtre.CoucheMetierId != null)
                    liste = liste.Where(x => x.CoucheMetierId == filtre.CoucheMetierId).ToList();
                if (filtre.CoucheMetier != null)
                    liste = liste.Where(x => x.CoucheMetier == _mapper.Map<LiaisonRelanceCoucheMetierEnum>(filtre.CoucheMetier)).ToList();
            }

            List<LiaisonRelance> liaisons = _mapper.Map<List<LiaisonRelance>>(liste);

            // lister relances
            IEnumerable<Guid> ids = liaisons.Select(l => l.Id);

            List<Relance> relances = await _relancesService.ListRelancesIdAsync(ids, cancellationToken);

            // TODO : vérifier si meilleure option que le foreach (pour les très grands nombres de données)
            // https://medium.com/@musheikh47/optimized-looping-in-c-d7a96f74d55a
            // Parallel.ForEach(liaisons,l => l.Relance = relances.FirstOrDefault(t => t.Id == l.Id));
            liaisons.ForEach(l => l.Relance = relances.FirstOrDefault(t => t.Id == l.Id));

            return _mapper.Map<List<LiaisonRelance>>(liaisons);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du filtrage des liaisons de relances par un filtre de liaison.", ex);
        }
    }

    public List<LiaisonRelance> FiltrerLiaisonsAvecRelances(List<LiaisonRelance> liaisons, RelanceFiltre? filtre, CancellationToken cancellationToken = default)
    {
        try
        {
            if (filtre != null)
            {
                if (filtre.Statut != null)
                    liaisons = liaisons.Where(x => x.Relance?.Statut == _mapper.Map<RelanceStatut>(filtre.Statut)).ToList();
                if (filtre.Type != null)
                    liaisons = liaisons.Where(x => x.Relance?.Type == _mapper.Map<RelanceType>(filtre.Type)).ToList();
                if (filtre.Frequence != null)
                    liaisons = liaisons.Where(x => x.Relance?.Frequence == _mapper.Map<RelanceFrequence>(filtre.Frequence)).ToList();
                if (filtre.Methode != null)
                    liaisons = liaisons.Where(x => x.Relance?.Methode == _mapper.Map<RelanceMethode>(filtre.Methode)).ToList();
                if (filtre.Message != null)
                    liaisons = liaisons.Where(x => x.Relance?.Message != null && x.Relance.Message.Contains(filtre.Message, StringComparison.CurrentCultureIgnoreCase)).ToList();
                if (filtre.EstAutomatique != null)
                    liaisons = liaisons.Where(x => x.Relance?.EstAutomatique == filtre.EstAutomatique).ToList();
                if (filtre.InclureSupprime is null or false)
                    liaisons = liaisons.Where(x => x.EstSupprime == false).ToList();
                if (filtre.CreationDate != null)
                    liaisons = liaisons.Where(x => x.CreationDate.Date == filtre.CreationDate.Value.Date).ToList();
                if (filtre.ModificationDate != null)
                    liaisons = liaisons.Where(x => x.ModificationDate.Date == filtre.ModificationDate.Value.Date).ToList();
                if (filtre.SuppressionDate != null)
                    liaisons = liaisons.Where(x => x.SuppressionDate.HasValue && x.SuppressionDate.Value.Date == filtre.SuppressionDate.Value.Date).ToList();
                if (filtre.DebutDate != null)
                    liaisons = liaisons.Where(x => x.Relance?.DebutDate?.Date == filtre.DebutDate.Value.Date).ToList();
                if (filtre.FinDate != null)
                    liaisons = liaisons.Where(x => x.Relance?.FinDate.Date == filtre.FinDate.Value.Date).ToList();
            }

            return _mapper.Map<List<LiaisonRelance>>(liaisons);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du filtrage des liaisons de relances par un filtre de relance.", ex);
        }
    }

    public List<LiaisonRelance> GetLiaisonsRelancesCoucheMetier(Guid idCoucheMetier, LiaisonRelanceCoucheMetier coucheMetier, CancellationToken cancellationToken)
    {
        try
        {
            List<LiaisonRelanceEntity> liste = _context.LiaisonsRelances
            .Where(x => x.CoucheMetierId == idCoucheMetier)
            .Where(x => x.CoucheMetier == _mapper.Map<LiaisonRelanceCoucheMetierEnum>(coucheMetier))
            .ToList();

            return _mapper.Map<List<LiaisonRelance>>(liste);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération des liaisons de relances en fonction de la couche métier associée.", ex);
        }
    }
}
