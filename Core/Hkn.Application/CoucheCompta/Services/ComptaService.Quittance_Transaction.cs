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

    public async Task<Quittance_Transaction> DeleteQuittance_TransactionAsync(Guid quittanceId, Guid transactionId, CancellationToken cancellationToken = default)
    {
        try
        {
            QuittanceEntity_TransactionEntity? entity = await _context.Quittances_Transactions.FirstOrDefaultAsync(a => a.QuittanceId == quittanceId && a.TransactionId == transactionId, cancellationToken: cancellationToken);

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

    public async Task<Quittance_Transaction> GetQuittance_TransactionByIdAsync(Guid quittanceId, Guid transactionId, CancellationToken cancellationToken = default)
    {
        try
        {
            // NOTE : vérifier l'utilitée du AsNoTracking dans les services GET
            QuittanceEntity_TransactionEntity? entity = await _context.Quittances_Transactions.AsNoTracking().FirstOrDefaultAsync(x => x.QuittanceId == quittanceId && x.TransactionId == transactionId, cancellationToken: cancellationToken);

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

            if (filtre.QuittanceId != null)
                query = query.Where(x => x.QuittanceId == filtre.QuittanceId);
            if (filtre.TransactionId != null)
                query = query.Where(x => x.TransactionId == filtre.TransactionId);

            List<QuittanceEntity_TransactionEntity> listeEntity = await query.ToListAsync();

            return _mapper.Map<List<Quittance_Transaction>>(listeEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du filtrage des liens quittance_transaction.", ex);
        }
    }
}