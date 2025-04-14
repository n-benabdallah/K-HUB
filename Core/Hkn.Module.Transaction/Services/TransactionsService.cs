using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using Hkn.Domain.Modules.Transactions.Entities;
using Hkn.Domain.Modules.Transactions.Enums;
using Hkn.Module.Transactions.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hkn.Module.Transactions.Services;

public partial class TransactionsService : ITransactionsService
{
    private readonly ILogger<TransactionsService> _logger;
    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;
    private readonly ITransactionsCBService _transactionsCBService;
    private readonly ILiensSystempayTransactionsService _liensSystempayTransactionsService;

    public TransactionsService(
        ILogger<TransactionsService> logger,
        IHokenDbContext context,
        IMapper mapper,
        ITransactionsCBService transactionsCBService,
        ILiensSystempayTransactionsService liensSystempayTransactionsService)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
        _transactionsCBService = transactionsCBService;
        _liensSystempayTransactionsService = liensSystempayTransactionsService;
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

    public async Task<List<T>> FilterTransactionsAsync<T,F>(F filtre, CancellationToken cancellationToken = default) where T : Transaction where F : TransactionFiltre
    {
        if (typeof(T) == typeof(TransactionCB))
        {
            List<TransactionCBEntity> transactionsEntity = await FiltreGenerique<TransactionCBEntity, F>(filtre, cancellationToken);
            return _mapper.Map<List<T>>(transactionsEntity);
        } 
        else if (typeof(T) == typeof(TransactionVirement))
        {
            List<TransactionVirementEntity> transactionsEntity = await FiltreGenerique<TransactionVirementEntity, F>(filtre, cancellationToken);
            return _mapper.Map<List<T>>(transactionsEntity);
        } 
        else if (typeof(T) == typeof(TransactionPrelevementCB))
        {
            List<TransactionPrelevementCBEntity> transactionsEntity = await FiltreGenerique<TransactionPrelevementCBEntity, F>(filtre, cancellationToken);
            return _mapper.Map<List<T>>(transactionsEntity);
        } 
        else
        {
            List<TransactionEntity> transactionsEntity = await FiltreGenerique<TransactionEntity, F>(filtre, cancellationToken);
            return _mapper.Map<List<T>>(transactionsEntity);
        }
    }

    private async Task<List<T>> FiltreGenerique<T, F>(F filtre, CancellationToken cancellationToken = default) where T : TransactionEntity where F : TransactionFiltre
    {
        try
        {
            IQueryable<T> query = _context.Transactions.OfType<T>().Where(x => true);

            if (filtre.InclureSupprime is null or false)
                query = query.Where(x => x.EstSupprime == false);
            if (filtre.HokenRibId != null)
                query = query.Where(x => x.HokenRibId == filtre.HokenRibId);

            if (filtre.Statut != null)
                query = query.Where(x => x.Statut == _mapper.Map<TransactionStatutEnum>(filtre.Statut));
            if (filtre.Type != null)
                query = query.Where(x => x.Type == _mapper.Map<TransactionTypeEnum>(filtre.Type));
            if (filtre.Mode != null)
                query = query.Where(x => x.Mode == _mapper.Map<TransactionModeEnum>(filtre.Mode));

            if (filtre.DateTransactionDebut != null)
                query = query.Where(x => x.DateTransaction.HasValue && x.DateTransaction.Value.Date >= filtre.DateTransactionDebut.Value.Date);
            if (filtre.DateTransactionFin != null)
                query = query.Where(x => x.DateTransaction.HasValue && x.DateTransaction.Value.Date <= filtre.DateTransactionFin.Value.Date);

            if (filtre.Montant != null)
                query = query.Where(x => x.Montant == filtre.Montant);

            if (filtre.CreationDate != null)
                query = query.Where(x => x.CreationDate.Date == filtre.CreationDate.Value.Date);
            if (filtre.ModificationDate != null)
                query = query.Where(x => x.ModificationDate.Date == filtre.ModificationDate.Value.Date);
            if (filtre.SuppressionDate != null)
                query = query.Where(x => x.SuppressionDate.HasValue && x.SuppressionDate.Value.Date == filtre.SuppressionDate.Value.Date);
            
            if (filtre.Libelle != null)
                query = query.Where(x => x.Libelle != null && EF.Functions.Like(x.Libelle, $"%{filtre.Libelle}%"));

            if (filtre.Devise != null)
                query = query.Where(x => x.Devise == _mapper.Map<TransactionDeviseEnum>(filtre.Devise));

            if (filtre is TransactionCBFiltre filtreCB && typeof(T) == typeof(TransactionCBEntity))
            {
                if (filtreCB.DateExpirationDebut != null)
                    query = query.Where(x => (x as TransactionCBEntity)!.DateExpirationLien.Date >= filtreCB.DateExpirationDebut.Value.Date);
                if (filtreCB.DateExpirationFin != null)
                    query = query.Where(x => (x as TransactionCBEntity)!.DateExpirationLien.Date <= filtreCB.DateExpirationFin.Value.Date);
            }

            if (filtre is TransactionVirementFiltre filtreVirement && typeof(T) == typeof(TransactionVirementEntity))
            {
                if (filtreVirement.ClientRibId != null)
                    query = query.Where(x => (x as TransactionVirementEntity)!.ClientRibId == filtreVirement.ClientRibId);
                if (filtreVirement.DateTransfertDebut != null)
                    query = query.Where(x => (x as TransactionVirementEntity)!.DateTransfert >= filtreVirement.DateTransfertDebut.Value.Date);
                if (filtreVirement.DateTransfertFin != null)
                    query = query.Where(x => (x as TransactionVirementEntity)!.DateTransfert <= filtreVirement.DateTransfertFin.Value.Date);
                if (filtreVirement.DateVirementDebut != null)
                    query = query.Where(x => (x as TransactionVirementEntity)!.DateVirement >= filtreVirement.DateVirementDebut.Value.Date);
                if (filtreVirement.DateVirementFin != null)
                    query = query.Where(x => (x as TransactionVirementEntity)!.DateVirement <= filtreVirement.DateVirementFin.Value.Date);
            }

            if (filtre is TransactionPrelevementCBFiltre filtrePrelevementCB && typeof(T) == typeof(TransactionPrelevementCBEntity))
            {
                if (filtrePrelevementCB.DatePrelevementDebut != null)
                    query = query.Where(x => (x as TransactionPrelevementCBEntity)!.DatePrelevement >= filtrePrelevementCB.DatePrelevementDebut.Value.Date);
                if (filtrePrelevementCB.DatePrelevementFin != null)
                    query = query.Where(x => (x as TransactionPrelevementCBEntity)!.DatePrelevement <= filtrePrelevementCB.DatePrelevementFin.Value.Date);
            }

            List<T> listeEntity = await query.ToListAsync();

            return _mapper.Map<List<T>>(listeEntity);            
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du filtrage des transactions.", ex);
        }
    }
}
