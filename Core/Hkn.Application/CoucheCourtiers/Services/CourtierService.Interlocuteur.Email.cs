using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Hkn.Domain.Application.CoucheCourtiers.Interlocuteurs.Entities;

namespace Hkn.Application.CoucheCourtiers.Services;
public partial class CourtierService : ICourtierService
{
    public async Task<InterlocuteurEmail> AddInterlocuteurEmailAsync(InterlocuteurEmail email, CancellationToken cancellationToken = default)
    {
        try
        {
            InterlocuteurEntity? interlocuteurEntity = await _context.Interlocuteurs.FindAsync([email.InterlocuteurId], cancellationToken: cancellationToken);

            if (interlocuteurEntity == null)
            {
                throw new ArgumentException(
                    "Cet interlocuteur n'existe pas.");
            }

            InterlocuteurEmailEntity emailEntity = _mapper.Map<InterlocuteurEmailEntity>(email);
            _ = await _context.InterlocuteurEmails.AddAsync(emailEntity, cancellationToken);

            return _mapper.Map<InterlocuteurEmail>(emailEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de l'ajout de l'email à l'interlocuteur.", ex);
        }
    }

    public async Task<InterlocuteurEmail> UpdateInterlocuteurEmailAsync(InterlocuteurEmail email, CancellationToken cancellationToken = default)
    {
        try
        {
            InterlocuteurEmailEntity? entity = await _context.InterlocuteurEmails.FindAsync([email.Id], cancellationToken: cancellationToken);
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

            return _mapper.Map<InterlocuteurEmail>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour de l'Email.", ex);
        }
    }

    public async Task<InterlocuteurEmail> SoftDeleteInterlocuteurEmailAsync(Guid id, Guid suppressionToken, CancellationToken cancellationToken = default)
    {
        try
        {
            InterlocuteurEmailEntity? entity = await _context.InterlocuteurEmails.FindAsync([id], cancellationToken: cancellationToken);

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

            _ = _context.InterlocuteurEmails.Remove(entity);

            return _mapper.Map<InterlocuteurEmail>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression de l'email.", ex);
        }
    }

    public async Task<InterlocuteurEmail> SoftRestoreInterlocuteurEmailAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            InterlocuteurEmailEntity? emailEntity = await _context.InterlocuteurEmails.FindAsync([id], cancellationToken: cancellationToken);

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

            return _mapper.Map<InterlocuteurEmail>(emailEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la restitution de l'email.", ex);
        }
    }

    public async Task<InterlocuteurEmail> GetInterlocuteurEmailByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            InterlocuteurEmailEntity? entity = await _context.InterlocuteurEmails.FindAsync([id], cancellationToken: cancellationToken);
            //.Include(a => a.Interlocuteur)
            //.FirstOrDefaultAsync(a => a.Id == id, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cet email n'existe pas.");
            }

            return _mapper.Map<InterlocuteurEmail>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de l'email par son Id.", ex);
        }
    }
}
