using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Groupements;
using Hkn.Domain.Application.CoucheCourtiers.Groupements;

namespace Hkn.Application.CoucheCourtiers.Services;
public partial class CourtierService : ICourtierService
{
    public async Task<Groupement> CreateGroupementAsync(Groupement groupement, CancellationToken cancellationToken = default)
    {
        try
        {
            GroupementEntity entity = _mapper.Map<GroupementEntity>(groupement);

            _ = await _context.Groupements.AddAsync(entity, cancellationToken);

            return _mapper.Map<Groupement>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création du groupement.", ex);
        }
    }
}
