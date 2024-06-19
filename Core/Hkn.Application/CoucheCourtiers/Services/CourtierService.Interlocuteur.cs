using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Hkn.Domain.Application.CoucheCourtiers.Interlocuteurs.Entities;

namespace Hkn.Application.CoucheCourtiers.Services;
public partial class CourtierService : ICourtierService
{
    public async Task<Interlocuteur> CreateInterlocuteurAsync(Interlocuteur interlocuteur, CancellationToken cancellationToken = default)
    {
        try
        {
            InterlocuteurEntity entity = _mapper.Map<InterlocuteurEntity>(interlocuteur);

            _ = await _context.Interlocuteurs.AddAsync(entity, cancellationToken);

            return _mapper.Map<Interlocuteur>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création de l'interlocuteur.", ex);
        }
    }

    public async Task<Interlocuteur> UpdateInterlocuteurAsync(Interlocuteur interlocuteur, CancellationToken cancellationToken = default)
    {
        try
        {
            InterlocuteurEntity? entity = await _context.Interlocuteurs.FindAsync([interlocuteur.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cet interlocuteur n'existe pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cet interlocuteur a été supprimée.");
            }

            _ = _mapper.Map(interlocuteur, entity);

            return _mapper.Map<Interlocuteur>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour de l'interlocuteur.", ex);
        }
    }
}
