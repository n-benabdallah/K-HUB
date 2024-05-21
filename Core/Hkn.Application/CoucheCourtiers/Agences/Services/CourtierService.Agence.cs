using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Application.CoucheCourtiers.Agences.Services;
public partial class CourtierService : ICourtierService
{
    public async Task<Agence> CreateAgenceAsync(Agence agence, CancellationToken cancellationToken = default)
    {
        try
        {
            // TODO : à supprimer
            //agence.CoordonneesBancairesIds = new List<Guid>();
            //agence.CoordonneesPostalesIds = new List<Guid>();
            //agence.EmailsIds = new List<Guid>();
            //agence.TelephonesIds = new List<Guid>();
            //agence.MomentsClesIds = new List<Guid>();
            agence.Groupements_AgencesIds = new List<Guid>();

            AgenceEntity entity = _mapper.Map<AgenceEntity>(agence);
            
            _ = await _context.Agences.AddAsync(entity, cancellationToken);

            return _mapper.Map<Agence>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création de l'agence.", ex);
        }
    }

    public async Task<Agence> UpdateAgenceAsync(Agence agence, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEntity? entity = await _context.Agences.FindAsync([agence.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette agence n'existe pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette agence a été supprimée.");
            }

            _ = _mapper.Map(agence, entity);

            return _mapper.Map<Agence>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour de l'agence.", ex);
        }
    }

    public async Task<Agence> DeleteAgenceAsync(Agence agence, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEntity? entity = await _context.Agences.FirstOrDefaultAsync(a => a.Id == agence.Id, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette agence n'existe pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette agence a déjà été supprimée.");
            }

            _ = _context.Agences.Remove(entity);

            return _mapper.Map<Agence>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression de l'agence.", ex);
        }
    }

    public async Task<Agence> RestoreAgenceAsync(Agence agence, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEntity? agenceEntity = await _context.Agences.FindAsync([agence.Id], cancellationToken: cancellationToken);

            if (agenceEntity == null)
            {
                throw new ArgumentException(
                    "Cette agence n'existe pas.");
            }

            if (!agenceEntity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette agence n'a pas été supprimée.");
            }

            agenceEntity.EstSupprime = false;
            agenceEntity.SuppressionDate = null;

            return _mapper.Map<Agence>(agenceEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la restitution de l'agence.", ex);
        }
    }

    public async Task<Agence> GetAgenceIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEntity? entity = await _context.Agences.FindAsync([id], cancellationToken: cancellationToken);
            //.Include(a => a.Emails)
            //.Include(a => a.Telephones)
            //.Include(a => a.CoordonneesBancaires)
            //.Include(a => a.CoordonneesPostales)
            //.Include(a => a.MomentsCles)
            //.FirstOrDefaultAsync(a => a.Id == id, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette agence n'existe pas.");
            }

            return _mapper.Map<Agence>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de l'agence par son Id.", ex);
        }
    }

    public async Task<bool> IsAgenceDeletedAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEntity? entity = await _context.Agences.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette agence n'existe pas.");
            }

            return entity.EstSupprime;
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la vérification de la suppression de l'agence.", ex);
        }
    }
}
