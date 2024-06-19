using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Hkn.Domain.Application.CoucheCourtiers.Interlocuteurs.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Application.CoucheCourtiers.Services;
public partial class CourtierService : ICourtierService
{
    public async Task<Interlocuteur> CreateInterlocuteurAsync(Interlocuteur interlocuteur, CancellationToken cancellationToken = default)
    {
        try
        {
            InterlocuteurEntity entity = _mapper.Map<InterlocuteurEntity>(interlocuteur);

            _ = await _context.Interlocuteurs.AddAsync(entity, cancellationToken);

            return _mapper.Map<Interlocuteur>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création de l'interlocuteur.", ex);
        }
    }

    public async Task<Interlocuteur> UpdateInterlocuteurAsync(Interlocuteur interlocuteur, CancellationToken cancellationToken = default)
    {
        try
        {
            InterlocuteurEntity? entity = await _context.Interlocuteurs.FindAsync([interlocuteur.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cet interlocuteur n'existe pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cet interlocuteur a été supprimée.");
            }

            _ = _mapper.Map(interlocuteur, entity);

            return _mapper.Map<Interlocuteur>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour de l'interlocuteur.", ex);
        }
    }

    public async Task<Interlocuteur> SoftDeleteInterlocuteurAsync(Guid id, Guid suppressionToken, CancellationToken cancellationToken = default)
    {
        try
        {
            InterlocuteurEntity? entity = await _context.Interlocuteurs.FirstOrDefaultAsync(a => a.Id == id, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette interlocuteur n'existe pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette interlocuteur a déjà été supprimée.");
            }

            entity.SuppressionToken = suppressionToken;

            _ = _context.Interlocuteurs.Remove(entity);

            return _mapper.Map<Interlocuteur>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression de l'interlocuteur.", ex);
        }
    }

    public async Task<Interlocuteur> SoftRestoreInterlocuteurAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            InterlocuteurEntity? interlocuteurEntity = await _context.Interlocuteurs.FindAsync([id], cancellationToken: cancellationToken);

            if (interlocuteurEntity == null)
            {
                throw new ArgumentException(
                    "Cette interlocuteur n'existe pas.");
            }

            if (!interlocuteurEntity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette interlocuteur n'a pas été supprimée.");
            }

            interlocuteurEntity.EstSupprime = false;
            interlocuteurEntity.SuppressionDate = null;
            interlocuteurEntity.SuppressionToken = null;

            return _mapper.Map<Interlocuteur>(interlocuteurEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la restitution de l'interlocuteur.", ex);
        }
    }

    public async Task<Interlocuteur> GetInterlocuteurByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            InterlocuteurEntity? entity = await _context.Interlocuteurs.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette interlocuteur n'existe pas.");
            }

            return _mapper.Map<Interlocuteur>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de l'interlocuteur par son Id.", ex);
        }
    }
}
