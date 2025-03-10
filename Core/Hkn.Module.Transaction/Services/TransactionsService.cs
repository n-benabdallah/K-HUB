using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using Hkn.Domain.Modules.Transactions.Entities;
using Hkn.Domain.Modules.Transactions.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;

namespace Hkn.Module.Transactions.Services;

public class TransactionsService : ITransactionsService
{
    private readonly ILogger<TransactionsService> _logger;
    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;

    public TransactionsService(
        ILogger<TransactionsService> logger,
        IHokenDbContext context,
        IMapper mapper)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
    }

    public async Task<Transaction> CreateTransactionAsync(Transaction transaction, CancellationToken cancellationToken = default)
    {
        try
        {
            if (transaction == null)
                throw new ArgumentNullException(nameof(transaction));

            TransactionEntity entity = _mapper.Map<TransactionEntity>(transaction);

            _ = await _context.Transactions.AddAsync(entity, cancellationToken);

            Transaction transactionCree = _mapper.Map<Transaction>(entity);

            return transactionCree;
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création de la transaction.", ex);
        }
    }

    public async Task<Transaction> DeleteTransactionAsync(Guid moduleId, CancellationToken cancellationToken = default)
    {
        try
        {
            TransactionEntity? transactionEntity = await _context.Transactions.FindAsync([moduleId], cancellationToken: cancellationToken);

            if (transactionEntity == null)
            {
                throw new ArgumentException(
                    "Cette transaction n'existe pas.");
            }

            if (transactionEntity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette transaction a déjà été supprimée.");
            }

            _ = _context.Transactions.Remove(transactionEntity);

            return _mapper.Map<Transaction>(transactionEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression de la transaction.", ex);
        }
    }

    public async Task<Transaction> GetTransactionByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            TransactionEntity? entity = await _context.Transactions.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette transaction n'existe pas.");
            }

            return _mapper.Map<Transaction>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de la transaction par son Id.", ex);
        }
    }

    public async Task<Transaction> GetTransactionByApplicationIdAsync(Guid applicationId, CancellationToken cancellationToken = default)
    {
        try
        {
            TransactionEntity? entity = await _context.Transactions.FirstOrDefaultAsync(q => q.ApplicationId == applicationId, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette transaction n'existe pas.");
            }

            return _mapper.Map<Transaction>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de la transaction par son Id Externe.", ex);
        }
    }


    public async Task<Transaction> UpdateTransactionAsync(Transaction transaction, CancellationToken cancellationToken = default)
    {
        try
        {
            TransactionEntity? entity = await _context.Transactions.FindAsync([transaction.ModuleId], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette transaction n'existe pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette transaction a été supprimée.");
            }

            if (entity.Statut == TransactionStatutEnum.Expire)
            {
                throw new ArgumentException(
                    "Le lien de la transaction a expiré.");
            }
            else if (entity.Statut == TransactionStatutEnum.Annule)
            {
                throw new ArgumentException(
                    "La transaction a été annulée");
            }

            _ = _mapper.Map(transaction, entity);

            return _mapper.Map<Transaction>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour de la transaction.", ex);
        }
    }
}
