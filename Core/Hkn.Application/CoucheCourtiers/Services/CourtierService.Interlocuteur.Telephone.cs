using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Hkn.Domain.Application.CoucheCourtiers.Interlocuteurs.Entities;
using Hkn.Domain.Common.Enums;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Application.CoucheCourtiers.Services;
public partial class CourtierService : ICourtierService
{
    public async Task<InterlocuteurTelephone> AddInterlocuteurTelephoneAsync(InterlocuteurTelephone telephone, CancellationToken cancellationToken = default)
    {
        try
        {
            InterlocuteurEntity? interlocuteurEntity = await _context.Interlocuteurs.FindAsync([telephone.InterlocuteurId], cancellationToken: cancellationToken);

            if (interlocuteurEntity == null)
            {
                throw new ArgumentException(
                    "Cette interlocuteur n'existe pas.");
            }

            InterlocuteurTelephoneEntity telephoneEntity = _mapper.Map<InterlocuteurTelephoneEntity>(telephone);
            _ = await _context.InterlocuteurTelephones.AddAsync(telephoneEntity, cancellationToken);

            return _mapper.Map<InterlocuteurTelephone>(telephoneEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de l'ajout du téléphone à l'interlocuteur.", ex);
        }
    }

    public async Task<InterlocuteurTelephone> UpdateInterlocuteurTelephoneAsync(InterlocuteurTelephone telephone, CancellationToken cancellationToken = default)
    {
        try
        {
            InterlocuteurTelephoneEntity? entity = await _context.InterlocuteurTelephones.FindAsync([telephone.Id], cancellationToken: cancellationToken);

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

            return _mapper.Map<InterlocuteurTelephone>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour du telephone.", ex);
        }
    }

    public async Task<InterlocuteurTelephone> SoftDeleteInterlocuteurTelephoneAsync(Guid id, Guid suppressionToken, CancellationToken cancellationToken = default)
    {
        try
        {
            InterlocuteurTelephoneEntity? entity = await _context.InterlocuteurTelephones.FindAsync([id], cancellationToken: cancellationToken);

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

            _ = _context.InterlocuteurTelephones.Remove(entity);

            return _mapper.Map<InterlocuteurTelephone>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression de l'email.", ex);
        }
    }

    public async Task<InterlocuteurTelephone> SoftRestoreInterlocuteurTelephoneAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            InterlocuteurTelephoneEntity? telephoneEntity = await _context.InterlocuteurTelephones.FindAsync([id], cancellationToken: cancellationToken);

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

            return _mapper.Map<InterlocuteurTelephone>(telephoneEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la restitution du telephone.", ex);
        }
    }

    public async Task<InterlocuteurTelephone> GetInterlocuteurTelephoneByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            InterlocuteurTelephoneEntity? entity = await _context.InterlocuteurTelephones.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ce téléphone n'existe pas.");
            }

            return _mapper.Map<InterlocuteurTelephone>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération du téléphone par son Id.", ex);
        }
    }

    public async Task<List<InterlocuteurTelephone>> FilterInterlocuteurTelephonesAsync(InterlocuteurTelephoneFiltre filtre, CancellationToken cancellationToken = default)
    {
        try
        {
            IQueryable<InterlocuteurTelephoneEntity> query = _context.InterlocuteurTelephones.Where(x => true);

            if (filtre.InclureSupprime is null or false)
                query = query.Where(x => x.EstSupprime == false);
            if (filtre.CreationDate != null)
                query = query.Where(x => x.CreationDate.Date == filtre.CreationDate.Value.Date);
            if (filtre.ModificationDate != null)
                query = query.Where(x => x.ModificationDate.Date == filtre.ModificationDate.Value.Date);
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
            if (filtre.InterlocuteurId != null)
                query = query.Where(x => x.InterlocuteurId == filtre.InterlocuteurId);
            if (filtre.Libelle != null)
                query = query.Where(x => x.Libelle == filtre.Libelle);
            if (filtre.NumeroTelephone != null)
                query = query.Where(x => x.NumeroTelephone == filtre.NumeroTelephone);
            if (filtre.Fonction != null)
                query = query.Where(x => x.Fonction == _mapper.Map<TelephoneFonctionEnum>(filtre.Fonction));

            List<InterlocuteurTelephoneEntity> listeEntity = await query.ToListAsync();

            return _mapper.Map<List<InterlocuteurTelephone>>(listeEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du filtrage des telephones.", ex);
        }
    }
}
