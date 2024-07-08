using AutoMapper.QueryableExtensions;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Groupements;
using Hkn.Domain.Application.CoucheCourtiers.Groupements;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;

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
            GroupementEntity? entity = await _context.Groupements.FirstOrDefaultAsync(a => a.Id == groupement.Id, cancellationToken: cancellationToken);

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
                    "Ce groupement a déjà été supprimé.");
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

    public async Task<Groupement> SoftRestoreGroupementAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            GroupementEntity? groupementEntity = await _context.Groupements.FindAsync([id], cancellationToken: cancellationToken);

            if (groupementEntity == null)
            {
                throw new ArgumentException(
                    "Ce groupement n'existe pas.");
            }

            if (!groupementEntity.EstSupprime)
            {
                throw new ArgumentException(
                    "Ce groupement n'a pas été supprimé.");
            }

            groupementEntity.EstSupprime = false;
            groupementEntity.SuppressionDate = null;
            groupementEntity.SuppressionToken = null;

            return _mapper.Map<Groupement>(groupementEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la restitution du groupement.", ex);
        }
    }

    public async Task<Groupement> GetGroupementByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            // NOTE : vérifier l'utilitée du AsNoTracking dans les services GET
            GroupementEntity? entity = await _context.Groupements.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ce groupement n'existe pas.");
            }

            return _mapper.Map<Groupement>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération du groupement par son Id.", ex);
        }
    }

    //public async Task<List<Groupement>> FilterGroupementsAsync(GroupementFiltre filtre, CancellationToken cancellationToken = default)
    //{
    //    try
    //    {
    //        IQueryable<GroupementEntity> query = _context.Groupements.AsNoTracking().Where(x => true);

    //        if (filtre.InclureSupprime is null or false)
    //            query = query.Where(x => x.EstSupprime == false);
    //        if (filtre.Libelle != null)
    //            query = query.Where(x => EF.Functions.Like(x.Libelle, $"%{filtre.Libelle}%"));
    //        if (filtre.CreationDate != null)
    //            query = query.Where(x => x.CreationDate.Date == filtre.CreationDate.Value.Date);
    //        if (filtre.SuppressionToken != null)
    //            query = query.Where(x => x.SuppressionToken == filtre.SuppressionToken);
    //        if (filtre.CreationUserId != null)
    //            query = query.Where(x => x.CreationUserId == filtre.CreationUserId);
    //        if (filtre.SuppressionUserId != null)
    //            query = query.Where(x => x.SuppressionUserId == filtre.SuppressionUserId);

    //        List<GroupementEntity> listeEntity = await query.ToListAsync();

    //        return _mapper.Map<List<Groupement>>(listeEntity);
    //    }
    //    catch (Exception ex)
    //    {
    //        throw new Exception("Erreur lors du filtrage des groupements.", ex);
    //    } 
    //}

    public async Task<List<Groupement>> FilterGroupementsAsync(GroupementFiltre filtre, Guid? agenceId, CancellationToken cancellationToken = default)
    {
        try
        {
            IQueryable<GroupementEntity?> query;

            if (agenceId != null)
                query = _context.Groupements_Agences.AsNoTracking().Where(x => x.AgenceId == agenceId).Select(x => x.Groupement);
            else
                query = _context.Groupements.AsNoTracking().Where(x => true);

            if (filtre.InclureSupprime is null or false)
                query = query.Where(x => x!.EstSupprime == false);
            if (filtre.Libelle != null)
                query = query.Where(x => EF.Functions.Like(x!.Libelle, $"%{filtre.Libelle}%"));
            if (filtre.CreationDate != null)
                query = query.Where(x => x!.CreationDate.Date == filtre.CreationDate.Value.Date);
            if (filtre.SuppressionToken != null)
                query = query.Where(x => x!.SuppressionToken == filtre.SuppressionToken);
            if (filtre.CreationUserId != null)
                query = query.Where(x => x!.CreationUserId == filtre.CreationUserId);
            if (filtre.SuppressionUserId != null)
                query = query.Where(x => x!.SuppressionUserId == filtre.SuppressionUserId);

            List<GroupementEntity?> listeEntity = await query.ToListAsync();

            return _mapper.Map<List<Groupement>>(listeEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du filtrage des groupements.", ex);
        }
    }
}