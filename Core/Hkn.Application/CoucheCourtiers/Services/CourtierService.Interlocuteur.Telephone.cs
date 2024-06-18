using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using Hkn.Domain.Application.CoucheCourtiers.Interlocuteurs.Entities;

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
}
