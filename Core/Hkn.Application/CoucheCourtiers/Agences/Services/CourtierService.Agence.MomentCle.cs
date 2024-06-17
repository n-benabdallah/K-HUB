using Hkn.Application.Common.Enums;
using Hkn.Application.CoucheCourtiers.Agences.Enums;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Enums;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Application.CoucheCourtiers.Agences.Services;
public partial class CourtierService : ICourtierService
{
    public async Task<AgenceMomentCle> AddAgenceMomentCleAsync(AgenceMomentCle moment, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEntity? agenceEntity = await _context.Agences.FindAsync([moment.AgenceId], cancellationToken: cancellationToken);

            if (agenceEntity == null)
            {
                throw new ArgumentException(
                    "Cette agence n'existe pas.");
            }

            AgenceMomentCleEntity momentEntity = _mapper.Map<AgenceMomentCleEntity>(moment);
            _ = await _context.AgenceMomentsCles.AddAsync(momentEntity, cancellationToken);

            return _mapper.Map<AgenceMomentCle>(momentEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de l'ajout du moment clé à l'agence.", ex);
        }
    }

    public async Task<AgenceMomentCle> SoftDeleteAgenceMomentCleAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceMomentCleEntity? entity = await _context.AgenceMomentsCles.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ce moment clé n'existe pas.");
            }

            _ = _context.AgenceMomentsCles.Remove(entity);

            return _mapper.Map<AgenceMomentCle>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression du moment clé.", ex);
        }
    }

    public async Task<AgenceMomentCle> GetAgenceMomentCleByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceMomentCleEntity? entity = await _context.AgenceMomentsCles.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ce moment clé n'existe pas.");
            }

            return _mapper.Map<AgenceMomentCle>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération du moment clé par son Id.", ex);
        }
    }

    public async Task<List<AgenceMomentCle>?> GetAgenceMomentsClesByAgenceIdAsync(Guid agenceId, CancellationToken cancellationToken = default)
    {
        try
        {
            List<AgenceMomentCleEntity>? entity = await _context.AgenceMomentsCles.Where(e => e.AgenceId == agenceId).ToListAsync();

            if (entity == null)
            {
                return null;
            }

            return _mapper.Map<List<AgenceMomentCle>>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération des moments clés par leur id d'agence.", ex);
        }
    }

    public async Task<List<AgenceMomentCle>> FilterAgenceMomentsClesAsync(AgenceMomentCleFiltre filtre, CancellationToken cancellationToken = default)
    {
        try
        {
            IQueryable<AgenceMomentCleEntity> query = _context.AgenceMomentsCles.Where(x => true);

            if (filtre.AgenceId != null)
                query = query.Where(x => x.AgenceId == filtre.AgenceId);
            if (filtre.Moment != null)
                query = query.Where(x => x.Evenement == _mapper.Map<AgenceEvenementEnum>(filtre.Moment));
            if (filtre.DebutDate != null)
                query = query.Where(x => x.MomentDate.Date >= filtre.DebutDate.Value.Date);
            if (filtre.FinDate != null)
                query = query.Where(x => x.MomentDate.Date <= filtre.FinDate.Value.Date);

            List<AgenceMomentCleEntity> listeEntity = await query.ToListAsync();

            return _mapper.Map<List<AgenceMomentCle>>(listeEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du filtrage des moments cles.", ex);
        }
    }
}
