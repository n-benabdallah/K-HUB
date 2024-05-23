using Hkn.Application.Common.Enums;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Hkn.Domain.Application.LienNotes.Entities;
using Hkn.Domain.Application.LienNotes.Enums;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;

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

    public async Task<AgenceEmail> DeleteEmailAsync(AgenceEmail email, Guid suppressionToken, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEmailEntity? entity = await _context.AgenceEmails.FindAsync([email.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException("Cet email n'existe pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cet email a déjà été supprimé.");
            }

            entity.SuppressionToken = suppressionToken;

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
                throw new ArgumentException("Cet email n'existe pas.");
            }

            if (!emailEntity.EstSupprime)
            {
                throw new ArgumentException("Cet email n'a pas été supprimé.");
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
    public async Task<List<AgenceEmail>> FilterEmailsAsync(AgenceEmailFiltre? filtre, CancellationToken cancellationToken = default)
    {
        try
        {
            List<AgenceEmailEntity> liste = await _context.AgenceEmails.ToListAsync();

            if (filtre != null)
            {
                if (filtre.AgenceId != null)
                    liste = liste.Where(x => x.AgenceId == filtre.AgenceId).ToList();
                if (filtre.Libelle != null)
                    liste = liste.Where(x => x.Libelle?.ToLower() == filtre.Libelle.ToLower()).ToList();
                if (filtre.AdresseMail != null)
                    liste = liste.Where(x => x.AdresseMail?.ToLower() == filtre.AdresseMail.ToLower()).ToList();
                if (filtre.Fonction != null)
                    liste = liste.Where(x => _mapper.Map<EmailFonction>(x.Fonction) == filtre.Fonction).ToList();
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

            return _mapper.Map<List<AgenceEmail>>(liste);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du filtrage des emails.", ex);
        }
    }
}
