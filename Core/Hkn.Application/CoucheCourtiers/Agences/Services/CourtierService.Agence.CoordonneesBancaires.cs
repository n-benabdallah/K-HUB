using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Application.CoucheCourtiers.Agences.Services;
public partial class CourtierService : ICourtierService
{
    public async Task<AgenceCoordonneesBancaires> AddCoordonneesBancairesAsync(AgenceCoordonneesBancaires coordonnees, Guid agenceId, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEntity? agenceEntity = await _context.Agences.FindAsync([agenceId], cancellationToken: cancellationToken);

            if (agenceEntity == null)
            {
                throw new ArgumentException(
                    "Cette agence n'existe pas.");
            }

            AgenceCoordonneesBancairesEntity coordonneesEntity = _mapper.Map<AgenceCoordonneesBancairesEntity>(coordonnees);
            _ = await _context.AgenceCoordonneesBancaires.AddAsync(coordonneesEntity, cancellationToken);

            return _mapper.Map<AgenceCoordonneesBancaires>(coordonneesEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de l'ajout des coordonnées bancaires à l'agence.", ex);
        }
    }

    public async Task<AgenceCoordonneesBancaires> UpdateCoordonneesBancairesAsync(AgenceCoordonneesBancaires coordonnees, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceCoordonneesBancairesEntity? entity = await _context.AgenceCoordonneesBancaires.FindAsync([coordonnees.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ces coordonnées bancaires n'existent pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Ces coordonnées bancaires ont été supprimées.");
            }

            _ = _mapper.Map(coordonnees, entity);

            return _mapper.Map<AgenceCoordonneesBancaires>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour des coordonnées bancaires.", ex);
        }
    }

    public async Task<AgenceCoordonneesBancaires> DeleteCoordonneesBancairesAsync(AgenceCoordonneesBancaires coordonnees, Guid suppressionToken, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceCoordonneesBancairesEntity? entity = await _context.AgenceCoordonneesBancaires.FindAsync([coordonnees.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ces coordonnees bancaires n'existent pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Ces coordonnees bancaires ont déjà été supprimées.");
            }

            entity.SuppressionToken = suppressionToken;

            _ = _context.AgenceCoordonneesBancaires.Remove(entity);

            return _mapper.Map<AgenceCoordonneesBancaires>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression des coordonnees bancaires.", ex);
        }
    }

    public async Task<AgenceCoordonneesBancaires> DeactivateCoordonneesBancairesAsync(AgenceCoordonneesBancaires coordonnees, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceCoordonneesBancairesEntity? entity = await _context.AgenceCoordonneesBancaires.FindAsync([coordonnees.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ces coordonnees bancaires n'existent pas.");
            }

            entity.EstActif = false; 
            entity.FinDate = DateTime.Now;

            return _mapper.Map<AgenceCoordonneesBancaires>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la désactivation des coordonnees bancaires.", ex);
        }
    }

    public async Task<AgenceCoordonneesBancaires> RestoreCoordonneesBancairesAsync(AgenceCoordonneesBancaires coordonnees, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceCoordonneesBancairesEntity? coordonneesEntity = await _context.AgenceCoordonneesBancaires.FindAsync([coordonnees.Id], cancellationToken: cancellationToken);

            if (coordonneesEntity == null)
            {
                throw new ArgumentException(
                    "Ces coordonnees bancaires n'existent pas.");
            }

            if (!coordonneesEntity.EstSupprime)
            {
                throw new ArgumentException(
                    "Ces coordonnees bancaires n'ont pas été supprimées.");
            }

            coordonneesEntity.EstSupprime = false;
            coordonneesEntity.SuppressionDate = null;

            return _mapper.Map<AgenceCoordonneesBancaires>(coordonneesEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la restitution des coordonnees bancaires.", ex);
        }
    }

    public async Task<AgenceCoordonneesBancaires> RemoveCoordonneesBancairesAsync(AgenceCoordonneesBancaires coordonnees, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceCoordonneesBancairesEntity? entity = await _context.AgenceCoordonneesBancaires.FindAsync([coordonnees.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ces coordonnees bancaires n'existent pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Ces coordonnees bancaires ont déjà été supprimées.");
            }

            if (!entity.EstActif)
            {
                throw new ArgumentException(
                    "Ces coordonnees bancaires ont déjà été désactivées.");
            }

            entity.EstActif = false;
            entity.FinDate = DateTime.UtcNow;

            return _mapper.Map<AgenceCoordonneesBancaires>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la désactivation des coordonnees bancaires.", ex);
        }
    }

    public async Task<AgenceCoordonneesBancaires> ReplaceCoordonneesBancairesAsync(AgenceCoordonneesBancaires coordonnees, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceCoordonneesBancairesEntity? entity = await _context.AgenceCoordonneesBancaires.FindAsync([coordonnees.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ces coordonnees bancaires n'existent pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Ces coordonnees bancaires ont été supprimées.");
            }

            if (entity.EstActif)
            {
                throw new ArgumentException(
                    "Ces coordonnees bancaires n'ont pas été désactivées.");
            }

            entity.EstActif = true;
            entity.FinDate = null;

            return _mapper.Map<AgenceCoordonneesBancaires>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la réactivation des coordonnees bancaires.", ex);
        }
    }

    public async Task<AgenceCoordonneesBancaires> GetCoordonneesBancairesIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceCoordonneesBancairesEntity? entity = await _context.AgenceCoordonneesBancaires.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ces coordonnées bancaires n'existent pas.");
            }

            return _mapper.Map<AgenceCoordonneesBancaires>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération des coordonnées bancaires par leur Id.", ex);
        }
    }

    public async Task<List<AgenceCoordonneesBancaires>> ListCoordonneesBancairesIdsAsync(List<Guid>? ids, CancellationToken cancellationToken = default)
    {
        try
        {
            if (ids == null)
            {
                return new List<AgenceCoordonneesBancaires>();
            }

            List<AgenceCoordonneesBancairesEntity> listeEntity = await _context.AgenceCoordonneesBancaires.Where(i => ids.Contains(i.Id)).ToListAsync();
            return _mapper.Map<List<AgenceCoordonneesBancaires>>(listeEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de la liste de coordonnées bancaires à partir de leur Id.", ex);
        }
    }
}
