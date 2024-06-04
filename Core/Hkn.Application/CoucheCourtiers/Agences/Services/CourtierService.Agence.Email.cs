using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Hkn.Domain.Common.Enums;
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
                //.IgnoreAutoIncludes()
                //.FirstOrDefaultAsync(a => a.Id == email.Id, cancellationToken: cancellationToken);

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

    public async Task<AgenceEmail> SoftDeleteEmailAsync(Guid id, Guid suppressionToken, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEmailEntity? entity = await _context.AgenceEmails.FindAsync([id], cancellationToken: cancellationToken);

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

    public async Task<AgenceEmail> SoftRestoreEmailAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEmailEntity? emailEntity = await _context.AgenceEmails.FindAsync([id], cancellationToken: cancellationToken);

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
            emailEntity.SuppressionToken = null;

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
            //.Include(a => a.Agence)
            //.FirstOrDefaultAsync(a => a.Id == id, cancellationToken: cancellationToken);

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

    // TODO : réorganiser l'ordre des filtres du moins gourmand au + gourmand 
    public async Task<List<AgenceEmail>> FilterEmailsAsync(AgenceEmailFiltre filtre, CancellationToken cancellationToken = default)
    {
        try
        {
            /*
            List<AgenceEmailEntity> listeEntity;
            if (liste == null)
            {
                listeEntity = await _context.AgenceEmails.ToListAsync();
            }
            else
            {
                IEnumerable<Guid> ids = liste.Select(l => l.Id);
                listeEntity = await _context.AgenceEmails.Where(i => ids.Contains(i.Id)).ToListAsync();
            }*/
            IQueryable<AgenceEmailEntity> query = _context.AgenceEmails.Where(x => true);

            if (filtre.AgenceId != null)
                query = query.Where(x => x.AgenceId == filtre.AgenceId);
            if (filtre.Libelle != null)
                query = query.Where(x => EF.Functions.Like(x.Libelle, $"%{filtre.Libelle}%"));
            if (filtre.AdresseMail != null)
                query = query.Where(x => x.AdresseMail == filtre.AdresseMail);
            if (filtre.Fonction != null)
                query = query.Where(x => x.Fonction == _mapper.Map<EmailFonctionEnum>(filtre.Fonction));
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

            List<AgenceEmailEntity> listeEntity = await query.ToListAsync();

            return _mapper.Map<List<AgenceEmail>>(listeEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du filtrage des emails.", ex);
        }
    }
    /*
    private bool ValidateFilter(AgenceEmailEntity email, AgenceEmailFiltre filtre)
    {
        try
        {
            if (filtre.AgenceId != null)
                if (email.AgenceId != filtre.AgenceId)
                    return false;
            if (filtre.Libelle != null)
                if (!EF.Functions.Like(email.Libelle, $"%{filtre.Libelle}%"))
                    return false;
            if (filtre.AdresseMail != null)
                if (email.AdresseMail != filtre.AdresseMail)
                    return false;
            if (filtre.Fonction != null)
                if (email.Fonction == _mapper.Map<EmailFonctionEnum>(filtre.Fonction))
                    return false;
            if (filtre.CreationDate != null)
                if (email.CreationDate.Date != filtre.CreationDate.Value.Date)
                    return false;
            if (filtre.ModificationDate != null)
                if (email.ModificationDate.Date != filtre.ModificationDate.Value.Date)
                    return false;
            if (filtre.InclureSupprime is null or false)
                if (email.EstSupprime != false)
                    return false;
            if (filtre.SuppressionDate != null)
                if (!email.SuppressionDate.HasValue || email.SuppressionDate.Value.Date != filtre.SuppressionDate.Value.Date)
                    return false;
            if (filtre.SuppressionToken != null)
                if (email.SuppressionToken != filtre.SuppressionToken)
                    return false;
            if (filtre.CreationUserId != null)
                if (email.CreationUserId != filtre.CreationUserId)
                    return false;
            if (filtre.ModificationUserId != null)
                if (email.ModificationUserId != filtre.ModificationUserId)
                    return false;
            if (filtre.SuppressionUserId != null)
                if (email.SuppressionUserId != filtre.SuppressionUserId)
                    return false;

            return true;
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du filtrage d'un email.", ex);
        }
    }*/
}
