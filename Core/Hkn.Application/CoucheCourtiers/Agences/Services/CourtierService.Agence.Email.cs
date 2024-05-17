using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Application.CoucheCourtiers.Agences.Services;
public partial class CourtierService : ICourtierService
{
    public async Task<AgenceEmail> AddEmailAsync(AgenceEmail email, Guid agenceId, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEntity? agenceEntity = await _context.Agences.FindAsync([agenceId], cancellationToken: cancellationToken);

            if (agenceEntity == null)
            {
                throw new ArgumentException(
                    "Cette agence n'existe pas.");
            }

            AgenceEmailEntity emailEntity = _mapper.Map<AgenceEmailEntity>(email);
            _ = await _context.AgenceEmails.AddAsync(emailEntity, cancellationToken);

            // TODO : à supprimer
            //if (agenceEntity.EmailsIds != null)
            //{
            //    agenceEntity.EmailsIds.Add(emailEntity.Id);
            //}

            return _mapper.Map<AgenceEmail>(emailEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de l'ajout de l'email à l'agence.", ex);
        }
    }

    public async Task<AgenceEmail> UpdateEmailAsync(AgenceEmail email, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEmailEntity? entity = await _context.AgenceEmails.FindAsync([email.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cet email n'existe pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cet email a été supprimé.");
            }

            _ = _mapper.Map(email, entity);

            return _mapper.Map<AgenceEmail>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour de l'Email.", ex);
        }
    }

    public async Task<AgenceEmail> DeleteEmailAsync(AgenceEmail email, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEmailEntity? entity = await _context.AgenceEmails.FindAsync([email.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cet email n'existe pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cet email a déjà été supprimé.");
            }

            _ = _context.AgenceEmails.Remove(entity);

            return _mapper.Map<AgenceEmail>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression de l'email.", ex);
        }
    }

    public async Task<AgenceEmail> RestoreEmailAsync(AgenceEmail email, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEmailEntity? emailEntity = await _context.AgenceEmails.FindAsync([email.Id], cancellationToken: cancellationToken);

            if (emailEntity == null)
            {
                throw new ArgumentException(
                    "Cet email n'existe pas.");
            }

            if (!emailEntity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cet email n'a pas été supprimé.");
            }

            emailEntity.EstSupprime = false;
            emailEntity.SuppressionDate = null;

            return _mapper.Map<AgenceEmail>(emailEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la restitution de l'email.", ex);
        }
    }

    public async Task<AgenceEmail> GetEmailIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEmailEntity? entity = await _context.AgenceEmails.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cet email n'existe pas.");
            }

            return _mapper.Map<AgenceEmail>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de l'email par son Id.", ex);
        }
    }

    // TODO : à modifier en liste emails via agence id
    public async Task<List<AgenceEmail>> ListEmailsIdsAsync(List<Guid>? ids, CancellationToken cancellationToken = default)
    {
        try
        {
            if (ids == null)
            {
                return new List<AgenceEmail>();
            }

            List<AgenceEmailEntity> listeEntity = await _context.AgenceEmails.Where(i => ids.Contains(i.Id)).ToListAsync();
            return _mapper.Map<List<AgenceEmail>>(listeEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de la liste d'emails à partir de leur Id.", ex);
        }
    }
}
