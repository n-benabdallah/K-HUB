using Hkn.Application.CoucheCompta.Models;
using Hkn.Domain.Application.CoucheCompta.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Application.CoucheCompta.Services;

public partial class ComptaService : IComptaService
{
    public async Task<Quittance> CreateQuittanceAsync(Quittance quittance, CancellationToken cancellationToken = default)
    {
        try
        {
            QuittanceEntity entity = _mapper.Map<QuittanceEntity>(quittance);

            _ = await _context.Quittances.AddAsync(entity, cancellationToken);

            return _mapper.Map<Quittance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création de l'quittance.", ex);
        }
    }

    public async Task<Quittance> UpdateQuittanceAsync(Quittance quittance, CancellationToken cancellationToken = default)
    {
        try
        {
            QuittanceEntity? entity = await _context.Quittances.FirstOrDefaultAsync(a => a.Id == quittance.Id, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette quittance n'existe pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette quittance a été supprimée.");
            }

            _ = _mapper.Map(quittance, entity);

            return _mapper.Map<Quittance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour de l'quittance.", ex);
        }
    }

    public async Task<Quittance> SoftDeleteQuittanceAsync(Guid id, Guid suppressionToken, CancellationToken cancellationToken = default)
    {
        try
        {
            QuittanceEntity? entity = await _context.Quittances.FirstOrDefaultAsync(a => a.Id == id, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette quittance n'existe pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette quittance a déjà été supprimée.");
            }

            entity.SuppressionToken = suppressionToken;

            _ = _context.Quittances.Remove(entity);

            return _mapper.Map<Quittance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression de l'quittance.", ex);
        }
    }

    public async Task<Quittance> GetQuittanceByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            QuittanceEntity? entity = await _context.Quittances.FirstOrDefaultAsync(x => x.Id == id, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette quittance n'existe pas.");
            }

            return _mapper.Map<Quittance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de l'quittance par son Id.", ex);
        }
    }
}
