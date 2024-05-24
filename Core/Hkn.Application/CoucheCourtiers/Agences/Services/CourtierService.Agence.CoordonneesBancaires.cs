using Hkn.Application.Common.Enums;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;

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

    public async Task<List<AgenceCoordonneesBancaires>> FilterCoordonneesBancairesAsync(AgenceCoordonneesBancairesFiltre? filtre, CancellationToken cancellationToken = default)
    {
        try
        {
            List<AgenceCoordonneesBancairesEntity> liste = await _context.AgenceCoordonneesBancaires.ToListAsync();

            if (filtre != null)
            {
                if (filtre.AgenceId != null)
                    liste = liste.Where(x => x.AgenceId == filtre.AgenceId).ToList();
                if (filtre.Type != null)
                    liste = liste.Where(x => _mapper.Map<CoordonneesBancairesType>(x.Type) == filtre.Type).ToList();
                if (filtre.Titulaire != null)
                    liste = liste.Where(x => x.Titulaire?.ToLower() == filtre.Titulaire.ToLower()).ToList();
                if (filtre.Domiciliation != null)
                    liste = liste.Where(x => x.Domiciliation?.ToLower() == filtre.Domiciliation.ToLower()).ToList();
                if (filtre.Iban != null)
                    liste = liste.Where(x => x.Iban?.ToLower() == filtre.Iban.ToLower()).ToList();
                if (filtre.Bic != null)
                    liste = liste.Where(x => x.Bic?.ToLower() == filtre.Bic.ToLower()).ToList();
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

            return _mapper.Map<List<AgenceCoordonneesBancaires>>(liste);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du filtrage des coordonnees bancairess.", ex);
        }
    }
}
