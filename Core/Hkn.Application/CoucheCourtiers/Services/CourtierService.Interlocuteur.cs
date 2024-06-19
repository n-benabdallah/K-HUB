using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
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
}
