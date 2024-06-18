using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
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
}
