using Hkn.Application.CoucheCompta.Enums;
using Hkn.Application.CoucheCompta.Models;
using Hkn.Application.Modules.Transactions.Models;
using Hkn.Domain.Application.CoucheCompta.Entities;
using Hkn.Domain.Application.CoucheCompta.Enums;
using Hkn.Domain.Modules.Transactions.Entities;
using Hkn.Domain.Modules.Transactions.Enums;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Application.CoucheCompta.Services;

public partial class ComptaService : IComptaService
{
    public async Task<Echeance> CreateEcheanceAsync(Echeance echeance, CancellationToken cancellationToken = default)
    {
        try
        {
            EcheanceEntity entity = _mapper.Map<EcheanceEntity>(echeance);

            _ = await _context.Echeances.AddAsync(entity, cancellationToken);

            return _mapper.Map<Echeance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création de l'echeance.", ex);
        }
    }

    public async Task<Echeance> UpdateEcheanceAsync(Echeance echeance, CancellationToken cancellationToken = default)
    {
        try
        {
            EcheanceEntity? entity = await _context.Echeances.FirstOrDefaultAsync(a => a.Id == echeance.Id, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette echeance n'existe pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette echeance a été supprimée.");
            }

            if (echeance.Statut != _mapper.Map<EcheanceStatut>(entity.Statut))
            {
                entity.StatutDate = DateTimeOffset.Now;
            }

            _ = _mapper.Map(echeance, entity);

            return _mapper.Map<Echeance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour de l'echeance.", ex);
        }
    }

    public async Task<Echeance> SoftDeleteEcheanceAsync(Guid id, Guid suppressionToken, CancellationToken cancellationToken = default)
    {
        try
        {
            EcheanceEntity? entity = await _context.Echeances.FirstOrDefaultAsync(a => a.Id == id, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette echeance n'existe pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette echeance a déjà été supprimée.");
            }

            entity.SuppressionToken = suppressionToken;

            _ = _context.Echeances.Remove(entity);

            return _mapper.Map<Echeance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression de l'echeance.", ex);
        }
    }

    public async Task<Echeance> GetEcheanceByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            EcheanceEntity? entity = await _context.Echeances.FirstOrDefaultAsync(x => x.Id == id, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette echeance n'existe pas.");
            }

            return _mapper.Map<Echeance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de l'echeance par son Id.", ex);
        }
    }

    public async Task<List<Echeance>> FilterEcheancesAsync(EcheanceFiltre filtre, CancellationToken cancellationToken = default)
    {
        try
        {
            IQueryable<EcheanceEntity> query = _context.Echeances.Where(x => true);

            if (filtre.DossierId != null)
                query = query.Where(x => x.DossierId == filtre.DossierId);
            if (filtre.InclureSupprime is null or false)
                query = query.Where(x => x.EstSupprime == false);

            if (filtre.Statut != null)
                query = query.Where(x => x.Statut == _mapper.Map<EcheanceStatutEnum>(filtre.Statut));
            if (filtre.Type != null)
                query = query.Where(x => x.Type == _mapper.Map<EcheanceTypeEnum>(filtre.Type));
            if (filtre.Nature != null)
                query = query.Where(x => x.Nature == _mapper.Map<EcheanceNatureEnum>(filtre.Nature));

            if (filtre.MontantTotal != null)
                query = query.Where(x => x.MontantTotal == filtre.MontantTotal);
            if (filtre.RestantDu != null)
                query = query.Where(x => x.RestantDu == filtre.RestantDu);

            if (filtre.IntervalleDebutDebutDate != null)
                query = query.Where(x => x.DebutDate.Date >= filtre.IntervalleDebutDebutDate.Value.Date);
            if (filtre.IntervalleFinDebutDate != null)
                query = query.Where(x => x.DebutDate.Date < filtre.IntervalleFinDebutDate.Value.Date);

            if (filtre.IntervalleDebutFinDate != null)
                query = query.Where(x => x.FinDate.HasValue && x.FinDate.Value.Date >= filtre.IntervalleDebutFinDate.Value.Date);
            if (filtre.IntervalleFinFinDate != null)
                query = query.Where(x => x.FinDate.HasValue && x.FinDate.Value.Date < filtre.IntervalleFinFinDate.Value.Date);

            if (filtre.IntervalleDebutMEDDate != null)
                query = query.Where(x => x.MEDDate.HasValue && x.MEDDate.Value.Date >= filtre.IntervalleDebutMEDDate.Value.Date);
            if (filtre.IntervalleFinMEDDate != null)
                query = query.Where(x => x.MEDDate.HasValue && x.MEDDate.Value.Date < filtre.IntervalleFinMEDDate.Value.Date);

            if (filtre.IntervalleDebutSUSPDate != null)
                query = query.Where(x => x.SUSPDate.HasValue && x.SUSPDate.Value.Date >= filtre.IntervalleDebutSUSPDate.Value.Date);
            if (filtre.IntervalleFinSUSPDate != null)
                query = query.Where(x => x.SUSPDate.HasValue && x.SUSPDate.Value.Date < filtre.IntervalleFinSUSPDate.Value.Date);

            if (filtre.IntervalleDebutRNPPDate != null)
                query = query.Where(x => x.RNPPDate.HasValue && x.RNPPDate.Value.Date >= filtre.IntervalleDebutRNPPDate.Value.Date);
            if (filtre.IntervalleFinRNPPDate != null)
                query = query.Where(x => x.RNPPDate.HasValue && x.RNPPDate.Value.Date < filtre.IntervalleFinRNPPDate.Value.Date);

            List<EcheanceEntity> listeEntity = await query.ToListAsync();

            return _mapper.Map<List<Echeance>>(listeEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du filtrage des echeances.", ex);
        }
    }
}
