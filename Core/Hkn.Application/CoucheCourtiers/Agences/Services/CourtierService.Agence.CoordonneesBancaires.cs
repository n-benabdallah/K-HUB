using Hkn.Application.Common.Enums;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Hkn.Domain.Common.Enums;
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

            if (!entity.EstActif)
            {
                throw new ArgumentException(
                    "Ces coordonnées bancaires ont été désactivées.");
            }

            _ = _mapper.Map(coordonnees, entity);

            return _mapper.Map<AgenceCoordonneesBancaires>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour des coordonnées bancaires.", ex);
        }
    }

    public async Task<AgenceCoordonneesBancaires> SoftDeleteCoordonneesBancairesAsync(AgenceCoordonneesBancaires coordonnees, Guid suppressionToken, CancellationToken cancellationToken = default)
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

            if (!entity.EstActif)
            {
                throw new ArgumentException(
                    "Ces coordonnees bancaires ont déjà été désactivées.");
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

    public async Task<AgenceCoordonneesBancaires> SoftRestoreCoordonneesBancairesAsync(AgenceCoordonneesBancaires coordonnees, CancellationToken cancellationToken = default)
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
            coordonneesEntity.SuppressionToken = null;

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

    // TODO : réorganiser l'ordre des filtres du moins gourmand au + gourmand 
    public async Task<List<AgenceCoordonneesBancaires>> FilterCoordonneesBancairesAsync(AgenceCoordonneesBancairesFiltre filtre, CancellationToken cancellationToken = default)
    {
        try
        {
            IQueryable<AgenceCoordonneesBancairesEntity> query = _context.AgenceCoordonneesBancaires.Where(x => true);

            if (filtre.AgenceId != null)
                query = query.Where(x => x.AgenceId == filtre.AgenceId);
            if (filtre.Type != null)
                query = query.Where(x => x.Type == _mapper.Map<CoordonneesBancairesTypeEnum>(filtre.Type));
            if (filtre.Titulaire != null)
                query = query.Where(x => x.Titulaire == filtre.Titulaire);
            if (filtre.Domiciliation != null)
                query = query.Where(x => EF.Functions.Like(x.Domiciliation, $"%{filtre.Domiciliation}%"));
            if (filtre.Iban != null)
                query = query.Where(x => x.Iban == filtre.Iban);
            if (filtre.Bic != null)
                query = query.Where(x => x.Bic == filtre.Bic);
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
                query = query.Where(x => x.DebutDate >= filtre.DebutDate);
            if (filtre.FinDate != null)
                query = query.Where(x => x.FinDate <= filtre.FinDate);

            List<AgenceCoordonneesBancairesEntity> listeEntity = await query.ToListAsync();

            return _mapper.Map<List<AgenceCoordonneesBancaires>>(listeEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du filtrage des coordonnees bancaires.", ex);
        }
    }
}
