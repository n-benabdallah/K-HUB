using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Application.CoucheCourtiers.Agences.Services;
public partial class CourtierService : ICourtierService
{
    public async Task<AgenceMomentCle> AddMomentCleAsync(AgenceMomentCle moment, Guid agenceId, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEntity? agenceEntity = await _context.Agences.FindAsync([agenceId], cancellationToken: cancellationToken);

            if (agenceEntity == null)
            {
                throw new ArgumentException(
                    "Cette agence n'existe pas.");
            }

            AgenceMomentCleEntity momentEntity = _mapper.Map<AgenceMomentCleEntity>(moment);
            _ = await _context.AgenceMomentsCles.AddAsync(momentEntity, cancellationToken);

            //if (agenceEntity.MomentsClesIds != null)
            //{
            //    agenceEntity.MomentsClesIds.Add(momentEntity.Id);
            //}

            return _mapper.Map<AgenceMomentCle>(momentEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de l'ajout du moment clé à l'agence.", ex);
        }
    }

    public async Task<AgenceMomentCle> DeleteMomentCleAsync(AgenceMomentCle moment, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceMomentCleEntity? entity = await _context.AgenceMomentsCles.FindAsync([moment.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ce moment clé n'existe pas.");
            }

            //AgenceEntity? agenceEntity = await _context.Agences.FirstOrDefaultAsync(e => e.MomentsClesIds != null && e.MomentsClesIds.Contains(moment.Id));

            _ = _context.AgenceMomentsCles.Remove(entity);

            //agenceEntity?.MomentsClesIds?.Remove(moment.Id);

            return _mapper.Map<AgenceMomentCle>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression du moment clé.", ex);
        }
    }

    public async Task<AgenceMomentCle> GetMomentCleIdAsync(Guid id, CancellationToken cancellationToken = default)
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

    public async Task<List<AgenceMomentCle>?> GetMomentsClesAgenceAsync(Guid agenceId, CancellationToken cancellationToken = default)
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
}
