using Hkn.Application.Common.Enums;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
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

    public async Task<AgenceTelephone> DeleteTelephoneAsync(AgenceTelephone telephone, Guid suppressionToken, CancellationToken cancellationToken = default)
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

    public async Task<AgenceTelephone> RestoreTelephoneAsync(AgenceTelephone telephone, CancellationToken cancellationToken = default)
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

    public async Task<List<AgenceTelephone>> FilterTelephonesAsync(AgenceTelephoneFiltre? filtre, CancellationToken cancellationToken = default)
    {
        try
        {
            List<AgenceTelephoneEntity> liste = await _context.AgenceTelephones.ToListAsync();

            if (filtre != null)
            {
                if (filtre.AgenceId != null)
                    liste = liste.Where(x => x.AgenceId == filtre.AgenceId).ToList();
                if (filtre.Libelle != null)
                    liste = liste.Where(x => x.Libelle?.ToLower() == filtre.Libelle.ToLower()).ToList();
                if (filtre.NumeroTelephone != null)
                    liste = liste.Where(x => x.NumeroTelephone == filtre.NumeroTelephone).ToList();
                if (filtre.Fonction != null)
                    liste = liste.Where(x => _mapper.Map<TelephoneFonction>(x.Fonction) == filtre.Fonction).ToList();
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

            }

            return _mapper.Map<List<AgenceTelephone>>(liste);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du filtrage des telephones.", ex);
        }
    }
}
