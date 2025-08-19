using Hkn.Application.CoucheCompta.Enums;
using Hkn.Application.CoucheCompta.Interfaces;
using Hkn.Application.CoucheCompta.Models;
using Hkn.Domain.Application.CoucheCompta.Entities;
using Hkn.Domain.Application.CoucheCompta.Enums;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Application.CoucheCompta.Services;

public partial class ComptaService : IComptaService
{
    public async Task<Quittance> CreateQuittanceAsync(Quittance quittance, CancellationToken cancellationToken = default)
    {
        try
        {
            QuittanceEntity entity = _mapper.Map<QuittanceEntity>(quittance);

            _ = await _context.Quittances.AddAsync(entity, cancellationToken);

            return _mapper.Map<Quittance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création de la quittance.", ex);
        }
    }

    public async Task<Quittance> UpdateQuittanceAsync(Quittance quittance, CancellationToken cancellationToken = default)
    {
        try
        {
            QuittanceEntity? entity = await _context.Quittances.FirstOrDefaultAsync(a => a.Id == quittance.Id, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette quittance n'existe pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette quittance a été supprimée.");
            }

            if (quittance.Statut != _mapper.Map<QuittanceStatut>(entity.Statut))
            {
                quittance.StatutDate = DateTimeOffset.Now;
            }

            _ = _mapper.Map(quittance, entity);

            return _mapper.Map<Quittance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour de la quittance.", ex);
        }
    }

    public async Task<Quittance> SoftDeleteQuittanceAsync(Guid id, Guid suppressionToken, CancellationToken cancellationToken = default)
    {
        try
        {
            QuittanceEntity? entity = await _context.Quittances.FirstOrDefaultAsync(a => a.Id == id, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette quittance n'existe pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette quittance a déjà été supprimée.");
            }

            entity.SuppressionToken = suppressionToken;

            _ = _context.Quittances.Remove(entity);

            return _mapper.Map<Quittance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression de la quittance.", ex);
        }
    }

    public async Task<Quittance> GetQuittanceByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            QuittanceEntity? entity = await _context.Quittances.FirstOrDefaultAsync(x => x.Id == id, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette quittance n'existe pas.");
            }

            return _mapper.Map<Quittance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de la quittance par son Id.", ex);
        }
    }

    public async Task<List<Quittance>> FilterQuittancesAsync(QuittanceFiltre filtre, CancellationToken cancellationToken = default)
    {
        try
        {
            IQueryable<QuittanceEntity> query = _context.Quittances.Where(x => true);

            if (filtre.EcheanceId != null)
                query = query.Where(x => x.EcheanceId == filtre.EcheanceId);
            if (filtre.ContratId != null)
                query = query.Where(x => x.ContratId == filtre.ContratId);
            if (filtre.InclureSupprime is null or false)
                query = query.Where(x => x.EstSupprime == false);

            if (filtre.Statut != null)
                query = query.Where(x => x.Statut == _mapper.Map<QuittanceStatutEnum>(filtre.Statut));
            if (filtre.Type != null)
                query = query.Where(x => x.Type == _mapper.Map<QuittanceTypeEnum>(filtre.Type));
            if (filtre.Nature != null)
                query = query.Where(x => x.Nature == _mapper.Map<QuittanceNatureEnum>(filtre.Nature));

            if (filtre.ClientSommeTTC != null)
                query = query.Where(x => x.ClientSommeTTC == filtre.ClientSommeTTC);

            List<QuittanceEntity> listeEntity = await query.ToListAsync();

            return _mapper.Map<List<Quittance>>(listeEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du filtrage des quittances.", ex);
        }
    }
}