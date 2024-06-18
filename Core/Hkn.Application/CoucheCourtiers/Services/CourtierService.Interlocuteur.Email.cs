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
}
