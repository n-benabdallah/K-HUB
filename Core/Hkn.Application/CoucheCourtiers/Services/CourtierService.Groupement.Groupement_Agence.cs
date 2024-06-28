using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Groupements;
using Hkn.Domain.Application.CoucheCourtiers.Groupements;

namespace Hkn.Application.CoucheCourtiers.Services;
public partial class CourtierService : ICourtierService
{
    public async Task<Groupement_Agence> CreateGroupement_AgenceAsync(Groupement_Agence groupement_agence, CancellationToken cancellationToken = default)
    {
        try
        {
            GroupementEntity_AgenceEntity entity = _mapper.Map<GroupementEntity_AgenceEntity>(groupement_agence);

            _ = await _context.Groupements_Agences.AddAsync(entity, cancellationToken);

            return _mapper.Map<Groupement_Agence>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création du groupement_agence.", ex);
        }
    }
}
