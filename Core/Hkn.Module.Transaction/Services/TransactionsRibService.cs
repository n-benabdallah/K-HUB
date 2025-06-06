using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using Hkn.Domain.Modules.Transactions.Entities;
using Microsoft.Extensions.Logging;

namespace Hkn.Module.TransactionsRib.Services;

public class TransactionsRibService : ITransactionsRibService
{
    private readonly ILogger<TransactionsRibService> _logger;
    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;
    public TransactionsRibService(
        ILogger<TransactionsRibService> logger,
        IHokenDbContext context,
        IMapper mapper)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
    }

    public async Task<TransactionRib> CreateTransactionRibAsync(TransactionRib transactionRib, CancellationToken cancellationToken = default)
    {
        try
        {
            if (transactionRib == null)
                throw new ArgumentNullException(nameof(transactionRib));

            TransactionRibEntity entity = _mapper.Map<TransactionRibEntity>(transactionRib);

            _ = await _context.TransactionsRib.AddAsync(entity, cancellationToken);

            TransactionRib transactionCree = _mapper.Map<TransactionRib>(entity);

            return transactionCree;
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création du RIB.", ex);
        }
    }

    public async Task<TransactionRib> DeleteTransactionRibAsync(Guid moduleId, CancellationToken cancellationToken = default)
    {
        try
        {
            TransactionRibEntity? transactionRibEntity = await _context.TransactionsRib.FindAsync([moduleId], cancellationToken: cancellationToken);

            if (transactionRibEntity == null)
            {
                throw new ArgumentException(
                    "Ce RIB n'existe pas.");
            }

            _ = _context.TransactionsRib.Remove(transactionRibEntity);

            return _mapper.Map<TransactionRib>(transactionRibEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression du RIB.", ex);
        }
    }

    public async Task<TransactionRib> GetTransactionRibByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            TransactionRibEntity? entity = await _context.TransactionsRib.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ce RIB n'existe pas.");
            }

            return _mapper.Map<TransactionRib>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération du RIB par son Id.", ex);
        }
    }

    public async Task<TransactionRib> UpdateTransactionRibAsync(TransactionRib transactionRib, CancellationToken cancellationToken = default)
    {
        try
        {
            TransactionRibEntity? entity = await _context.TransactionsRib.FindAsync([transactionRib.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ce RIB n'existe pas.");
            }

            _ = _mapper.Map(transactionRib, entity);

            return _mapper.Map<TransactionRib>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du mise à jour du RIB.", ex);
        }
    }
}
