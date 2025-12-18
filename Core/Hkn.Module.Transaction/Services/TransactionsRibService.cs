using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using Hkn.Domain.Common.Enums;
using Hkn.Domain.Modules.Transactions.Entities;
using Microsoft.EntityFrameworkCore;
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

    public async Task<TransactionRib> SoftDeleteTransactionRibAsync(Guid moduleId, CancellationToken cancellationToken = default)
    {
        try
        {
            TransactionRibEntity? transactionRibEntity = await _context.TransactionsRib.FindAsync([moduleId], cancellationToken: cancellationToken);

            if (transactionRibEntity == null)
            {
                throw new ArgumentException(
                    "Ce RIB n'existe pas.");
            }

            if (transactionRibEntity.EstSupprime)
            {
                throw new ArgumentException(
                    "Ce RIB a déjà été supprimé.");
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

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Ce RIB a été supprimé.");
            }

            _ = _mapper.Map(transactionRib, entity);

            return _mapper.Map<TransactionRib>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du mise à jour du RIB.", ex);
        }
    }

    public async Task<List<TransactionRib>> FilterTransactionsRibsAsync(TransactionRibFiltre filtre, CancellationToken cancellationToken = default)
    {
        try
        {
            IQueryable<TransactionRibEntity> query = _context.TransactionsRib.Where(x => true);

            if (filtre.InclureSupprime is null or false)
                query = query.Where(x => x.EstSupprime == false);

            if (filtre.Iban != null)
                query = query.Where(x => x.Iban == filtre.Iban);
            if (filtre.Bic != null)
                query = query.Where(x => x.Bic == filtre.Bic);

            if (filtre.Titulaire != null)
                query = query.Where(x => x.Titulaire == filtre.Titulaire);
            if (filtre.Type != null)
                query = query.Where(x => x.Type == _mapper.Map<CoordonneesBancairesTypeEnum>(filtre.Type));
            if (filtre.Domiciliation != null)
                query = query.Where(x => EF.Functions.Like(x.Domiciliation, $"%{filtre.Domiciliation}%"));

            if (filtre.SuppressionToken != null)
                query = query.Where(x => x.SuppressionToken == filtre.SuppressionToken);
            if (filtre.CreationDate != null)
            {
                DateTimeOffset start = new DateTimeOffset(filtre.CreationDate.Value.Date, filtre.CreationDate.Value.Offset);
                DateTimeOffset endExclusive = start.AddDays(1);
                query = query.Where(x => x.CreationDate >= start && x.CreationDate < endExclusive);
            }

            if (filtre.SuppressionDate != null)
            {
                DateTimeOffset start = new DateTimeOffset(filtre.SuppressionDate.Value.Date, filtre.SuppressionDate.Value.Offset);
                DateTimeOffset endExclusive = start.AddDays(1);
                query = query.Where(x => x.SuppressionDate.HasValue
                                         && x.SuppressionDate.Value >= start
                                         && x.SuppressionDate.Value < endExclusive);
            }

            if (filtre.ModificationDate != null)
            {
                DateTimeOffset start = new DateTimeOffset(filtre.ModificationDate.Value.Date, filtre.ModificationDate.Value.Offset);
                DateTimeOffset endExclusive = start.AddDays(1);
                query = query.Where(x => x.ModificationDate >= start && x.ModificationDate < endExclusive);
            }

            List<TransactionRibEntity> listeEntity = await query.ToListAsync();

            return _mapper.Map<List<TransactionRib>>(listeEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du filtrage des RIB.", ex);
        }
    }
}
