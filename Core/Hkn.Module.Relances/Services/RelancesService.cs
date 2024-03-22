using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Application.Modules.Relances.Enums;
using Hkn.Application.Modules.Relances.Models;
using Hkn.Domain.Modules.Relances.Entities;
using Hkn.Domain.Modules.Relances.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hkn.Module.Relances.Services;

public class RelancesService : IRelancesService
{
    private readonly ILogger<RelancesService> _logger;
    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;
    public RelancesService(
        ILogger<RelancesService> logger,
        IHokenDbContext context,
        IMapper mapper)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
    }

    public async Task<Relance> CreateRelanceAsync(Relance relance, CancellationToken cancellationToken = default)
    {
        try
        {
            RelanceEntity entity = _mapper.Map<RelanceEntity>(relance);

            _ = await _context.Relances.AddAsync(entity, cancellationToken);

            return _mapper.Map<Relance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création de la relance.", ex);
        }
    }

    public async Task<Relance> DeleteRelanceAsync(Relance relance, CancellationToken cancellationToken = default)
    {
        try
        {
            RelanceEntity? relanceEntity = await _context.Relances.FindAsync([relance.ExterneId], cancellationToken: cancellationToken);
            LiaisonRelanceEntity? liaisonEntity = await _context.LiaisonsRelances.FindAsync([relance.Id], cancellationToken: cancellationToken);

            if (relanceEntity == null || liaisonEntity == null)
            {
                throw new ArgumentException(
                    "Cette relance n'existe pas.");
            }

            if (relanceEntity.EstSupprime || liaisonEntity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette relance a déjà été supprimée.");
            }

            _ = _context.Relances.Remove(relanceEntity);
            _ = _context.LiaisonsRelances.Remove(liaisonEntity);

            return _mapper.Map<Relance>(relanceEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression de la relance.", ex);
        }
    }

    public async Task<Relance> GetRelanceIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            RelanceEntity? entity = await _context.Relances.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette relance n'existe pas.");
            }

            return _mapper.Map<Relance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de la relance par son Id.", ex);
        }
    }

    public async Task<Relance> GetRelanceExterneIdAsync(Guid externeId, CancellationToken cancellationToken = default)
    {
        try
        {
            RelanceEntity? entity = await _context.Relances.FirstOrDefaultAsync(q => q.ApplicationId == externeId, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette relance n'existe pas.");
            }

            return _mapper.Map<Relance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de la relance par son Id Externe.", ex);
        }
    }

    public async Task<Relance> UpdateRelanceAsync(Relance relance, CancellationToken cancellationToken = default)
    {
        try
        {
            RelanceEntity? entity = await _context.Relances.FindAsync([relance.ExterneId], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette relance n'existe pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette relance a été supprimée.");
            }

            if (entity.Statut == RelanceStatutEnum.Annule)
            {
                throw new ArgumentException(
                    "Cette relance a été annulée.");
            }

            if (entity.Statut == RelanceStatutEnum.Termine)
            {
                throw new ArgumentException(
                    "Cette relance est terminée.");
            }

            // Lancer une relance
            if (relance.Statut == RelanceStatut.EnCours && (entity.Statut is RelanceStatutEnum.Cree or RelanceStatutEnum.Prevu))
            {
                relance.DebutDate = DateTime.UtcNow;
            }

            // Automatiser une relance
            if (relance.EstAutomatique && !entity.EstAutomatique && entity.DebutDate == null && relance.DebutDate == null)
            {
                throw new ArgumentException(
                    "Il faut une date de début pour automatiser une relance.");
            }

            _ = _mapper.Map(relance, entity);

            return _mapper.Map<Relance>(relance);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour de la relance.", ex);
        }
    }
}
