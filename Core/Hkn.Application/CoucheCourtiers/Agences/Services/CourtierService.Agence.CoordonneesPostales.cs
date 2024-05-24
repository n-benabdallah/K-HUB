using Hkn.Application.Common.Enums;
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

    public async Task<List<AgenceCoordonneesPostales>> FilterCoordonneesPostalesAsync(AgenceCoordonneesPostalesFiltre? filtre, CancellationToken cancellationToken = default)
    {
        try
        {
            List<AgenceCoordonneesPostalesEntity> liste = await _context.AgenceCoordonneesPostales.ToListAsync();

            if (filtre != null)
            {
                if (filtre.AgenceId != null)
                    liste = liste.Where(x => x.AgenceId == filtre.AgenceId).ToList();
                if (filtre.Type != null)
                    liste = liste.Where(x => _mapper.Map<CoordonneesPostalesType>(x.Type) == filtre.Type).ToList();
                if (filtre.NumeroVoie != null)
                    liste = liste.Where(x => x.NumeroVoie == filtre.NumeroVoie).ToList();
                if (filtre.Bis != null)
                    liste = liste.Where(x => x.Bis?.ToLower() == filtre.Bis.ToLower()).ToList();
                if (filtre.TypeVoie != null)
                    liste = liste.Where(x => x.TypeVoie?.ToLower() == filtre.TypeVoie.ToLower()).ToList();
                if (filtre.LibelleVoie != null)
                    liste = liste.Where(x => x.LibelleVoie?.ToLower() == filtre.LibelleVoie.ToLower()).ToList();
                if (filtre.ComplementAdresse != null)
                    liste = liste.Where(x => x.ComplementAdresse?.ToLower() == filtre.ComplementAdresse.ToLower()).ToList();
                if (filtre.CodeCommune != null)
                    liste = liste.Where(x => x.CodeCommune?.ToLower() == filtre.CodeCommune.ToLower()).ToList();
                if (filtre.CodePostal != null)
                    liste = liste.Where(x => x.CodePostal?.ToLower() == filtre.CodePostal.ToLower()).ToList();
                if (filtre.LibelleCommune != null)
                    liste = liste.Where(x => x.LibelleCommune?.ToLower() == filtre.LibelleCommune.ToLower()).ToList();
                if (filtre.Cedex != null)
                    liste = liste.Where(x => x.Cedex?.ToLower() == filtre.Cedex.ToLower()).ToList();
                if (filtre.CodePaysEtranger != null)
                    liste = liste.Where(x => x.CodePaysEtranger?.ToLower() == filtre.CodePaysEtranger.ToLower()).ToList();
                if (filtre.Adresse != null)
                    liste = liste.Where(x => x.Adresse?.ToLower() == filtre.Adresse.ToLower()).ToList();
                if (filtre.Latitude != null)
                    liste = liste.Where(x => x.Latitude?.ToLower() == filtre.Latitude.ToLower()).ToList();
                if (filtre.Longitude != null)
                    liste = liste.Where(x => x.Longitude?.ToLower() == filtre.Longitude.ToLower()).ToList();
                if (filtre.CreationDate != null)
                    liste = liste.Where(x => x.CreationDate.Date == filtre.CreationDate.Value.Date).ToList();
                if (filtre.ModificationDate != null)
                    liste = liste.Where(x => x.ModificationDate.Date == filtre.ModificationDate.Value.Date).ToList();
                if (filtre.InclureSupprime is null or false)
                    liste = liste.Where(x => x.EstSupprime == false).ToList();
                if (filtre.SuppressionDate != null)
                    liste = liste.Where(x => x.SuppressionDate.HasValue && x.SuppressionDate.Value.Date == filtre.SuppressionDate.Value.Date).ToList();
                if (filtre.SuppressionToken != null)
                    liste = liste.Where(x => x.SuppressionToken == filtre.SuppressionToken).ToList();
                if (filtre.CreationUserId != null)
                    liste = liste.Where(x => x.CreationUserId == filtre.CreationUserId).ToList();
                if (filtre.ModificationUserId != null)
                    liste = liste.Where(x => x.ModificationUserId == filtre.ModificationUserId).ToList();
                if (filtre.SuppressionUserId != null)
                    liste = liste.Where(x => x.SuppressionUserId == filtre.SuppressionUserId).ToList();
                if (filtre.InclureNonActif is null or false)
                    liste = liste.Where(x => x.EstActif == true).ToList();
                if (filtre.DebutDate != null)
                    liste = liste.Where(x => x.DebutDate?.Date >= filtre.DebutDate.Value.Date).ToList();
                if (filtre.FinDate != null)
                    liste = liste.Where(x => x.FinDate?.Date <= filtre.FinDate.Value.Date).ToList();
            }

            return _mapper.Map<List<AgenceCoordonneesPostales>>(liste);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du filtrage des coordonnees postales.", ex);
        }
    }
}
