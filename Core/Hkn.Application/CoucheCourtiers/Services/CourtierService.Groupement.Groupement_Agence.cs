using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using Hkn.Application.CoucheCourtiers.Models.Groupements;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Hkn.Domain.Application.CoucheCourtiers.Groupements;
using Microsoft.EntityFrameworkCore;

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

    public async Task<Groupement_Agence> UpdateGroupement_AgenceAsync(Groupement_Agence groupement_agence, CancellationToken cancellationToken = default)
    {
        try
        {
            GroupementEntity_AgenceEntity? entity = await _context.Groupements_Agences.FirstOrDefaultAsync(a => a.GroupementId == groupement_agence.GroupementId && a.AgenceId == groupement_agence.AgenceId, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ce groupement_agence n'existe pas.");
            }

            _ = _mapper.Map(groupement_agence, entity);

            return _mapper.Map<Groupement_Agence>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour du groupement_agence.", ex);
        }
    }

    public async Task<Groupement_Agence> DeleteGroupement_AgenceAsync(Guid groupementId, Guid agenceId, CancellationToken cancellationToken = default)
    {
        try
        {
            GroupementEntity_AgenceEntity? entity = await _context.Groupements_Agences.FirstOrDefaultAsync(a => a.GroupementId == groupementId && a.AgenceId == agenceId, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ce groupement_agence n'existe pas.");
            }

            _ = _context.Groupements_Agences.Remove(entity);

            return _mapper.Map<Groupement_Agence>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression du groupement_agence.", ex);
        }
    }

    public async Task<Groupement_Agence> GetGroupement_AgenceByIdAsync(Guid groupementId, Guid agenceId, CancellationToken cancellationToken = default)
    {
        try
        {
            // NOTE : vérifier l'utilitée du AsNoTracking dans les services GET
            GroupementEntity_AgenceEntity? entity = await _context.Groupements_Agences.AsNoTracking().FirstOrDefaultAsync(x => x.GroupementId == groupementId && x.AgenceId == agenceId, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ce groupement_agence n'existe pas.");
            }

            return _mapper.Map<Groupement_Agence>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération du groupement_agence par son Id.", ex);
        }
    }
}

