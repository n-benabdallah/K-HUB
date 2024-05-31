using Hkn.Application.Common.Enums;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Hkn.Domain.Common.Enums;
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

            if (!entity.EstActif)
            {
                throw new ArgumentException(
                    "Ces coordonnées postales ont été désactivées.");
            }

            _ = _mapper.Map(coordonnees, entity);

            return _mapper.Map<AgenceCoordonneesPostales>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour des coordonnées postales.", ex);
        }
    }

    public async Task<AgenceCoordonneesPostales> SoftDeleteCoordonneesPostalesAsync(AgenceCoordonneesPostales coordonnees, Guid suppressionToken, CancellationToken cancellationToken = default)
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

            if (!entity.EstActif)
            {
                throw new ArgumentException(
                    "Ces coordonnees postales ont déjà été désactivées.");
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

    public async Task<AgenceCoordonneesPostales> SoftRestoreCoordonneesPostalesAsync(AgenceCoordonneesPostales coordonnees, CancellationToken cancellationToken = default)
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
            coordonneesEntity.SuppressionToken = null;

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

    public async Task<List<AgenceCoordonneesPostales>> FilterCoordonneesPostalesAsync(AgenceCoordonneesPostalesFiltre filtre, CancellationToken cancellationToken = default)
    {
        try
        {
            IQueryable<AgenceCoordonneesPostalesEntity> query = _context.AgenceCoordonneesPostales.Where(x => true);

            if (filtre.AgenceId != null)
                query = query.Where(x => x.AgenceId == filtre.AgenceId);
            if (filtre.Type != null)
                query = query.Where(x => x.Type == _mapper.Map<CoordonneesPostalesTypeEnum>(filtre.Type));
            if (filtre.NumeroVoie != null)
                query = query.Where(x => x.NumeroVoie == filtre.NumeroVoie);
            if (filtre.Bis != null)
                query = query.Where(x => x.Bis == filtre.Bis);
            if (filtre.TypeVoie != null)
                query = query.Where(x => x.TypeVoie == filtre.TypeVoie);
            if (filtre.LibelleVoie != null)
                query = query.Where(x => EF.Functions.Like(x.LibelleVoie, $"%{filtre.LibelleVoie}%"));
            if (filtre.ComplementAdresse != null)
                query = query.Where(x => EF.Functions.Like(x.ComplementAdresse, $"%{filtre.ComplementAdresse}%"));
            if (filtre.CodeCommune != null)
                query = query.Where(x => x.CodeCommune == filtre.CodeCommune);
            if (filtre.CodePostal != null)
                query = query.Where(x => x.CodePostal == filtre.CodePostal);
            if (filtre.LibelleCommune != null)
                query = query.Where(x => EF.Functions.Like(x.LibelleCommune, $"%{filtre.LibelleCommune}%"));
            if (filtre.Cedex != null)
                query = query.Where(x => x.Cedex == filtre.Cedex);
            if (filtre.CodePaysEtranger != null)
                query = query.Where(x => x.CodePaysEtranger == filtre.CodePaysEtranger);
            if (filtre.Adresse != null)
                query = query.Where(x => EF.Functions.Like(x.Adresse, $"%{filtre.Adresse}%"));
            if (filtre.Latitude != null)
                query = query.Where(x => x.Latitude == filtre.Latitude);
            if (filtre.Longitude != null)
                query = query.Where(x => x.Longitude == filtre.Longitude);
            if (filtre.CreationDate != null)
                query = query.Where(x => x.CreationDate.Date == filtre.CreationDate.Value.Date);
            if (filtre.ModificationDate != null)
                query = query.Where(x => x.ModificationDate.Date == filtre.ModificationDate.Value.Date);
            if (filtre.InclureSupprime is null or false)
                query = query.Where(x => x.EstSupprime == false);
            if (filtre.SuppressionDate != null)
                query = query.Where(x => x.SuppressionDate.HasValue && x.SuppressionDate.Value.Date == filtre.SuppressionDate.Value.Date);
            if (filtre.SuppressionToken != null)
                query = query.Where(x => x.SuppressionToken == filtre.SuppressionToken);
            if (filtre.CreationUserId != null)
                query = query.Where(x => x.CreationUserId == filtre.CreationUserId);
            if (filtre.ModificationUserId != null)
                query = query.Where(x => x.ModificationUserId == filtre.ModificationUserId);
            if (filtre.SuppressionUserId != null)
                query = query.Where(x => x.SuppressionUserId == filtre.SuppressionUserId);
            if (filtre.InclureNonActif is null or false)
                query = query.Where(x => x.EstActif == true);
            if (filtre.DebutDate != null)
                query = query.Where(x => x.DebutDate >= filtre.DebutDate.Value.Date);
            if (filtre.FinDate != null)
                query = query.Where(x => x.FinDate <= filtre.FinDate.Value.Date);

            List<AgenceCoordonneesPostalesEntity> listeEntity = await query.ToListAsync();

            return _mapper.Map<List<AgenceCoordonneesPostales>>(listeEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du filtrage des coordonnees postales.", ex);
        }
    }
}
