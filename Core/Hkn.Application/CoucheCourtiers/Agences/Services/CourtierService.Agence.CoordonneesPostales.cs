using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Application.CoucheCourtiers.Agences.Services;
public partial class CourtierService : ICourtierService
{
    public async Task<AgenceCoordonneesPostales> AddCoordonneesPostalesAsync(AgenceCoordonneesPostales coordonnees, Guid agenceId, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEntity? agenceEntity = await _context.Agences.FindAsync([agenceId], cancellationToken: cancellationToken);

            if (agenceEntity == null)
            {
                throw new ArgumentException(
                    "Cette agence n'existe pas.");
            }

            AgenceCoordonneesPostalesEntity coordonneesEntity = _mapper.Map<AgenceCoordonneesPostalesEntity>(coordonnees);
            _ = await _context.AgenceCoordonneesPostales.AddAsync(coordonneesEntity, cancellationToken);

            return _mapper.Map<AgenceCoordonneesPostales>(coordonneesEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de l'ajout des coordonnées postales à l'agence.", ex);
        }
    }

    public async Task<AgenceCoordonneesPostales> UpdateCoordonneesPostalesAsync(AgenceCoordonneesPostales coordonnees, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceCoordonneesPostalesEntity? entity = await _context.AgenceCoordonneesPostales.FindAsync([coordonnees.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ces coordonnées postales n'existent pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Ces coordonnées postales ont été supprimées.");
            }

            _ = _mapper.Map(coordonnees, entity);

            return _mapper.Map<AgenceCoordonneesPostales>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour des coordonnées postales.", ex);
        }
    }

    public async Task<AgenceCoordonneesPostales> DeleteCoordonneesPostalesAsync(AgenceCoordonneesPostales coordonnees, Guid suppressionToken, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceCoordonneesPostalesEntity? entity = await _context.AgenceCoordonneesPostales.FindAsync([coordonnees.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ces coordonnees postales n'existent pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Ces coordonnees postales ont déjà été supprimées.");
            }

            entity.SuppressionToken = suppressionToken;

            _ = _context.AgenceCoordonneesPostales.Remove(entity);

            return _mapper.Map<AgenceCoordonneesPostales>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression des coordonnees postales.", ex);
        }
    }

    public async Task<AgenceCoordonneesPostales> DeactivateCoordonneesPostalesAsync(AgenceCoordonneesPostales coordonnees, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceCoordonneesPostalesEntity? entity = await _context.AgenceCoordonneesPostales.FindAsync([coordonnees.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ces coordonnees postales n'existent pas.");
            }

            entity.EstActif = false;
            entity.FinDate = DateTime.Now;

            return _mapper.Map<AgenceCoordonneesPostales>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la désactivation des coordonnees postales.", ex);
        }
    }

    public async Task<AgenceCoordonneesPostales> RestoreCoordonneesPostalesAsync(AgenceCoordonneesPostales coordonnees, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceCoordonneesPostalesEntity? coordonneesEntity = await _context.AgenceCoordonneesPostales.FindAsync([coordonnees.Id], cancellationToken: cancellationToken);

            if (coordonneesEntity == null)
            {
                throw new ArgumentException(
                    "Ces coordonnees postales n'existent pas.");
            }

            if (!coordonneesEntity.EstSupprime)
            {
                throw new ArgumentException(
                    "Ces coordonnees postales n'ont pas été supprimées.");
            }

            coordonneesEntity.EstSupprime = false;
            coordonneesEntity.SuppressionDate = null;

            return _mapper.Map<AgenceCoordonneesPostales>(coordonneesEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la restitution des coordonnees postales.", ex);
        }
    }
    
    public async Task<AgenceCoordonneesPostales> RemoveCoordonneesPostalesAsync(AgenceCoordonneesPostales coordonnees, CancellationToken cancellationToken = default)
        {
            try
            {
                AgenceCoordonneesPostalesEntity? entity = await _context.AgenceCoordonneesPostales.FindAsync([coordonnees.Id], cancellationToken: cancellationToken);

                if (entity == null)
                {
                    throw new ArgumentException(
                        "Ces coordonnees postales n'existent pas.");
                }

                if (entity.EstSupprime)
                {
                    throw new ArgumentException(
                        "Ces coordonnees postales ont déjà été supprimées.");
                }

                if (!entity.EstActif)
                {
                    throw new ArgumentException(
                        "Ces coordonnees postales ont déjà été désactivées.");
                }

                entity.EstActif = false;
                entity.FinDate = DateTime.UtcNow;

                return _mapper.Map<AgenceCoordonneesPostales>(entity);
            }
            catch (Exception ex)
            {
                throw new Exception("Erreur lors de la désactivation des coordonnees postales.", ex);
            }
        }

    public async Task<AgenceCoordonneesPostales> ReplaceCoordonneesPostalesAsync(AgenceCoordonneesPostales coordonnees, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceCoordonneesPostalesEntity? entity = await _context.AgenceCoordonneesPostales.FindAsync([coordonnees.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ces coordonnees postales n'existent pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Ces coordonnees postales ont déjà été supprimées.");
            }

            if (entity.EstActif)
            {
                throw new ArgumentException(
                    "Ces coordonnees postales n'ont pas été désactivées.");
            }

            entity.EstActif = true;
            entity.FinDate = null;

            return _mapper.Map<AgenceCoordonneesPostales>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la réactivation des coordonnees postales.", ex);
        }
    }

    public async Task<AgenceCoordonneesPostales> GetCoordonneesPostalesIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceCoordonneesPostalesEntity? entity = await _context.AgenceCoordonneesPostales.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ces coordonnées postales n'existent pas.");
            }

            return _mapper.Map<AgenceCoordonneesPostales>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération des coordonnées postales par leur Id.", ex);
        }
    }

    public async Task<List<AgenceCoordonneesPostales>> ListCoordonneesPostalesIdsAsync(List<Guid>? ids, CancellationToken cancellationToken = default)
    {
        try
        {
            if (ids == null)
            {
                return new List<AgenceCoordonneesPostales>();
            }

            List<AgenceCoordonneesPostalesEntity> listeEntity = await _context.AgenceCoordonneesPostales.Where(i => ids.Contains(i.Id)).ToListAsync();
            return _mapper.Map<List<AgenceCoordonneesPostales>>(listeEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de la liste de coordonnées postales  à partir de leur Id.", ex);
        }
    }
}
