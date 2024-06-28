using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using Hkn.Application.CoucheCourtiers.Models.Groupements;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Hkn.Domain.Application.CoucheCourtiers.Groupements;
using Microsoft.EntityFrameworkCore;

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

    public async Task<Groupement> UpdateGroupementAsync(Groupement groupement, CancellationToken cancellationToken = default)
    {
        try
        {
            GroupementEntity_AgenceEntity? entity = await _context.Groupements_Agences.FirstOrDefaultAsync(a => a.GroupementId == groupement.Id, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ce groupement n'existe pas.");
            }

            _ = _mapper.Map(groupement, entity);

            return _mapper.Map<Groupement>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour du groupement.", ex);
        }
    }

    public async Task<Groupement> SoftDeleteGroupementAsync(Guid id, Guid suppressionToken, CancellationToken cancellationToken = default)
    {
        try
        {
            GroupementEntity? entity = await _context.Groupements.FirstOrDefaultAsync(a => a.Id == id, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ce groupement n'existe pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Ce groupement a déjà été supprimée.");
            }

            entity.SuppressionToken = suppressionToken;

            _ = _context.Groupements.Remove(entity);

            return _mapper.Map<Groupement>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression du groupement.", ex);
        }
    }
}
