using Hkn.Application.Common.Enums;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Application.CoucheCourtiers.Agences.Services;
public partial class CourtierService : ICourtierService
{
    public async Task<AgenceCompagnie> CreateCompagnieAsync(AgenceCompagnie compagnie, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceCompagnieEntity entity = _mapper.Map<AgenceCompagnieEntity>(compagnie);

            _ = await _context.AgenceCompagnies.AddAsync(entity, cancellationToken);

            return _mapper.Map<AgenceCompagnie>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création de la compagnie.", ex);
        }
    }

    public async Task<AgenceCompagnie> AddCompagnieAsync(AgenceCompagnie compagnie, Guid agenceId, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEntity? agenceEntity = await _context.Agences.FindAsync([agenceId], cancellationToken: cancellationToken);

            if (agenceEntity == null)
            {
                throw new ArgumentException(
                    "Cette agence n'existe pas.");
            }

            AgenceCompagnieEntity compagnieEntity = _mapper.Map<AgenceCompagnieEntity>(compagnie);
            _ = await _context.AgenceCompagnies.AddAsync(compagnieEntity, cancellationToken);

            //agenceEntity.CompagnieId = compagnieEntity.Id;

            return _mapper.Map<AgenceCompagnie>(compagnieEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de l'ajout de la compagnie à l'agence.", ex);
        }
    }

    public async Task<AgenceCompagnie> UpdateCompagnieAsync(AgenceCompagnie compagnie, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceCompagnieEntity? entity = await _context.AgenceCompagnies.FindAsync([compagnie.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette compagnie n'existe pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette compagnie a été supprimée.");
            }

            _ = _mapper.Map(compagnie, entity);

            return _mapper.Map<AgenceCompagnie>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour de la compagnie.", ex);
        }
    }

    public async Task<AgenceCompagnie> DeleteCompagnieAsync(AgenceCompagnie compagnie, Guid suppressionToken,  CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceCompagnieEntity? entity = await _context.AgenceCompagnies.FindAsync([compagnie.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette compagnie n'existe pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette compagnie a déjà été supprimée.");
            }

            entity.SuppressionToken = suppressionToken;

            _ = _context.AgenceCompagnies.Remove(entity);

            return _mapper.Map<AgenceCompagnie>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression de la compagnie.", ex);
        }
    }

    public async Task<AgenceCompagnie> RestoreCompagnieAsync(AgenceCompagnie compagnie, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceCompagnieEntity? compagnieEntity = await _context.AgenceCompagnies.FindAsync([compagnie.Id], cancellationToken: cancellationToken);

            if (compagnieEntity == null)
            {
                throw new ArgumentException(
                    "Cette compagnie n'existe pas.");
            }

            if (!compagnieEntity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette compagnie n'a pas été supprimée.");
            }

            compagnieEntity.EstSupprime = false;
            compagnieEntity.SuppressionDate = null;

            return _mapper.Map<AgenceCompagnie>(compagnieEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la restitution de la compagnie.", ex);
        }
    }

    public async Task<AgenceCompagnie> GetCompagnieIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceCompagnieEntity? entity = await _context.AgenceCompagnies.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette compagnie n'existe pas.");
            }

            return _mapper.Map<AgenceCompagnie>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de la compagnie par son Id.", ex);
        }
    }

    public async Task<AgenceCompagnie?> GetCompagnieLibelleAsync(string libelle, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceCompagnieEntity? entity = await _context.AgenceCompagnies.FirstOrDefaultAsync(s => s.Libelle != null && s.Libelle.ToLower() == libelle.ToLower());

            if (entity == null)
            {
                return null;
            }

            return _mapper.Map<AgenceCompagnie>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de la compagnie par son libellé.", ex);
        }
    }

    public async Task<List<AgenceCompagnie>> FilterCompagniesAsync(AgenceCompagnieFiltre? filtre, CancellationToken cancellationToken = default)
    {
        try
        {
            List<AgenceCompagnieEntity> liste = await _context.AgenceCompagnies.ToListAsync();

            if (filtre != null)
            {
                if (filtre.Libelle != null)
                    liste = liste.Where(x => x.Libelle?.ToLower() == filtre.Libelle.ToLower()).ToList();
                if (filtre.CreationDate != null)
                    liste = liste.Where(x => x.CreationDate.Date == filtre.CreationDate.Value.Date).ToList();
                if (filtre.ModificationDate != null)
                    liste = liste.Where(x => x.ModificationDate.Date == filtre.ModificationDate.Value.Date).ToList();
                if (filtre.InclureSupprime is null or false)
                    liste = liste.Where(x => x.EstSupprime == false).ToList();
                if (filtre.SuppressionDate != null)
                    liste = liste.Where(x => x.SuppressionDate.HasValue && x.SuppressionDate.Value.Date == filtre.SuppressionDate.Value.Date).ToList();
                if (filtre.SuppressionToken != null)
                    liste = liste.Where(x => x.SuppressionToken == filtre.SuppressionToken).ToList();
                if (filtre.CreationUserId != null)
                    liste = liste.Where(x => x.CreationUserId == filtre.CreationUserId).ToList();
                if (filtre.ModificationUserId != null)
                    liste = liste.Where(x => x.ModificationUserId == filtre.ModificationUserId).ToList();
                if (filtre.SuppressionUserId != null)
                    liste = liste.Where(x => x.SuppressionUserId == filtre.SuppressionUserId).ToList();
            }

            return _mapper.Map<List<AgenceCompagnie>>(liste);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du filtrage des compagnies.", ex);
        }
    }
}
