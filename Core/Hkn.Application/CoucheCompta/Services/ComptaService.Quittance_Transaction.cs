using Hkn.Application.CoucheCompta.Interfaces;
using Hkn.Application.CoucheCompta.Models;
using Hkn.Domain.Application.CoucheCompta.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Application.CoucheCompta.Services;

public partial class ComptaService : IComptaService
{
    public async Task<Quittance_Transaction> CreateQuittance_TransactionAsync(Quittance_Transaction quittance_transaction, CancellationToken cancellationToken = default)
    {
        try
        {
            QuittanceEntity_TransactionEntity entity = _mapper.Map<QuittanceEntity_TransactionEntity>(quittance_transaction);

            _ = await _context.Quittances_Transactions.AddAsync(entity, cancellationToken);

            return _mapper.Map<Quittance_Transaction>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création de la quittance_transaction.", ex);
        }
    }

    public async Task<Quittance_Transaction> UpdateQuittance_TransactionAsync(Quittance_Transaction quittance_transaction, CancellationToken cancellationToken = default)
    {
        try
        {
            QuittanceEntity_TransactionEntity? entity = await _context.Quittances_Transactions.FirstOrDefaultAsync(a => a.Id == quittance_transaction.Id, cancellationToken: cancellationToken);
            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette quittance_transaction n'existe pas.");
            }

            _ = _mapper.Map(quittance_transaction, entity);

            return _mapper.Map<Quittance_Transaction>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour de la quittance_transaction", ex);
        }
    }

    public async Task<Quittance_Transaction> DeleteQuittance_TransactionAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            QuittanceEntity_TransactionEntity? entity = await _context.Quittances_Transactions.FirstOrDefaultAsync(a => a.Id == id, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette quittance_transaction n'existe pas.");
            }

            _ = _context.Quittances_Transactions.Remove(entity);

            return _mapper.Map<Quittance_Transaction>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression de la quittance_transaction.", ex);
        }
    }

    public async Task<Quittance_Transaction> GetQuittance_TransactionByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            // NOTE : vérifier l'utilitée du AsNoTracking dans les services GET
            QuittanceEntity_TransactionEntity? entity = await _context.Quittances_Transactions.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette quittance_transaction n'existe pas.");
            }

            return _mapper.Map<Quittance_Transaction>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de la quittance_transaction par son Id.", ex);
        }
    }

    public async Task<List<Quittance_Transaction>> FilterQuittances_TransactionsAsync(Quittance_TransactionFiltre filtre, CancellationToken cancellationToken = default)
    {
        try
        {
            IQueryable<QuittanceEntity_TransactionEntity> query = _context.Quittances_Transactions.AsNoTracking().Where(x => true);

            if (filtre.DossierId != null)
                query = query.Where(x => x.DossierId == filtre.DossierId);
            if (filtre.QuittanceId != null)
                query = query.Where(x => x.QuittanceId == filtre.QuittanceId);
            if (filtre.TransactionId != null)
                query = query.Where(x => x.TransactionId == filtre.TransactionId);
            if (filtre.Montant != null)
                query = query.Where(x => x.Montant == filtre.Montant);
            if (filtre.AffectationDate != null)
                query = query.Where(x => x.AffectationDate.HasValue && filtre.AffectationDate.HasValue && x.AffectationDate.Value.Date == filtre.AffectationDate.Value.Date);

            List<QuittanceEntity_TransactionEntity> listeEntity = await query.ToListAsync();

            return _mapper.Map<List<Quittance_Transaction>>(listeEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du filtrage des liens quittance_transaction.", ex);
        }
    }
}