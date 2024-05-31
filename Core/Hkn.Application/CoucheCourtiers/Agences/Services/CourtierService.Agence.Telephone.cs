using Hkn.Application.Common.Enums;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Hkn.Domain.Common.Enums;
using Hkn.Domain.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Application.CoucheCourtiers.Agences.Services;
public partial class CourtierService : ICourtierService
{
    public async Task<AgenceTelephone> AddTelephoneAsync(AgenceTelephone telephone, Guid agenceId, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEntity? agenceEntity = await _context.Agences.FindAsync([agenceId], cancellationToken: cancellationToken);

            if (agenceEntity == null)
            {
                throw new ArgumentException(
                    "Cette agence n'existe pas.");
            }

            AgenceTelephoneEntity telephoneEntity = _mapper.Map<AgenceTelephoneEntity>(telephone);
            _ = await _context.AgenceTelephones.AddAsync(telephoneEntity, cancellationToken);

            return _mapper.Map<AgenceTelephone>(telephoneEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de l'ajout du téléphone à l'agence.", ex);
        }
    }

    public async Task<AgenceTelephone> UpdateTelephoneAsync(AgenceTelephone telephone, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceTelephoneEntity? entity = await _context.AgenceTelephones.FindAsync([telephone.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ce telephone n'existe pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Ce telephone a été supprimé.");
            }

            _ = _mapper.Map(telephone, entity);

            return _mapper.Map<AgenceTelephone>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour du telephone.", ex);
        }
    }

    public async Task<AgenceTelephone> SoftDeleteTelephoneAsync(AgenceTelephone telephone, Guid suppressionToken, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceTelephoneEntity? entity = await _context.AgenceTelephones.FindAsync([telephone.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ce telephone n'existe pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Ce telephone a déjà été supprimé.");
            }

            entity.SuppressionToken = suppressionToken;

            _ = _context.AgenceTelephones.Remove(entity);

            return _mapper.Map<AgenceTelephone>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression de l'email.", ex);
        }
    }

    public async Task<AgenceTelephone> SoftRestoreTelephoneAsync(AgenceTelephone telephone, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceTelephoneEntity? telephoneEntity = await _context.AgenceTelephones.FindAsync([telephone.Id], cancellationToken: cancellationToken);

            if (telephoneEntity == null)
            {
                throw new ArgumentException(
                    "Ce telephone n'existe pas.");
            }

            if (!telephoneEntity.EstSupprime)
            {
                throw new ArgumentException(
                    "Ce telephone n'a pas été supprimé.");
            }

            telephoneEntity.EstSupprime = false;
            telephoneEntity.SuppressionDate = null;
            telephoneEntity.SuppressionToken = null;

            return _mapper.Map<AgenceTelephone>(telephoneEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la restitution du telephone.", ex);
        }
    }

    public async Task<AgenceTelephone> GetTelephoneIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceTelephoneEntity? entity = await _context.AgenceTelephones.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ce téléphone n'existe pas.");
            }

            return _mapper.Map<AgenceTelephone>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération du téléphone par son Id.", ex);
        }
    }

    // TODO : réorganiser l'ordre des filtres du moins gourmand au + gourmand 
    public async Task<List<AgenceTelephone>> FilterTelephonesAsync(AgenceTelephoneFiltre filtre, CancellationToken cancellationToken = default)
    {
        try
        {
            IQueryable<AgenceTelephoneEntity> query = _context.AgenceTelephones.Where(x => true);

            if (filtre.AgenceId != null)
                query = query.Where(x => x.AgenceId == filtre.AgenceId);
            if (filtre.Libelle != null)
                query = query.Where(x => x.Libelle == filtre.Libelle);
            if (filtre.NumeroTelephone != null)
                query = query.Where(x => x.NumeroTelephone == filtre.NumeroTelephone);
            if (filtre.Fonction != null)
                query = query.Where(x => x.Fonction == _mapper.Map<TelephoneFonctionEnum>(filtre.Fonction));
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

            List<AgenceTelephoneEntity> listeEntity = await query.ToListAsync();

            return _mapper.Map<List<AgenceTelephone>>(listeEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du filtrage des telephones.", ex);
        }
    }
}
