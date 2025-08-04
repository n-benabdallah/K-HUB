using Hkn.Application.CoucheCompta.Models;
using Hkn.Domain.Application.CoucheCompta.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Application.CoucheCompta.Services;

public partial class ComptaService : IComptaService
{
    public async Task<Echeance> CreateEcheanceAsync(Echeance echeance, CancellationToken cancellationToken = default)
    {
        try
        {
            EcheanceEntity entity = _mapper.Map<EcheanceEntity>(echeance);

            _ = await _context.Echeances.AddAsync(entity, cancellationToken);

            return _mapper.Map<Echeance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création de l'echeance.", ex);
        }
    }

    public async Task<Echeance> UpdateEcheanceAsync(Echeance echeance, CancellationToken cancellationToken = default)
    {
        try
        {
            EcheanceEntity? entity = await _context.Echeances.FirstOrDefaultAsync(a => a.Id == echeance.Id, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette echeance n'existe pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette echeance a été supprimée.");
            }

            _ = _mapper.Map(echeance, entity);

            return _mapper.Map<Echeance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour de l'echeance.", ex);
        }
    }

    public async Task<Echeance> SoftDeleteEcheanceAsync(Guid id, Guid suppressionToken, CancellationToken cancellationToken = default)
    {
        try
        {
            EcheanceEntity? entity = await _context.Echeances.FirstOrDefaultAsync(a => a.Id == id, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette echeance n'existe pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette echeance a déjà été supprimée.");
            }

            entity.SuppressionToken = suppressionToken;

            _ = _context.Echeances.Remove(entity);

            return _mapper.Map<Echeance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression de l'echeance.", ex);
        }
    }

    public async Task<Echeance> GetEcheanceByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            EcheanceEntity? entity = await _context.Echeances.FirstOrDefaultAsync(x => x.Id == id, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette echeance n'existe pas.");
            }

            return _mapper.Map<Echeance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de l'echeance par son Id.", ex);
        }
    }
}
