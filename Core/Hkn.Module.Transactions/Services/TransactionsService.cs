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
    private readonly ISystempayService _systempayService;
    private readonly ILiensSystempayTransactionsCBService _liensSystempayTransactionsCBService;
    private readonly ILiensSystempayTransactionsPrelevementCBService _liensSystempayTransactionsPrelevementCBService;
    private readonly ILotPrelevementsService _lotsPrelevementsService;
    private readonly ILotVirementsService _lotsVirementsService;
    private readonly IXmlSepaGeneratorService _xmlSepaGeneratorService;
    private readonly IAbonnementsService _abonnementsService;

    public TransactionsService(
        ILogger<TransactionsService> logger,
        IHokenDbContext context,
        IMapper mapper,
        ISystempayService systempayService,
        ILiensSystempayTransactionsCBService liensSystempayTransactionsCBService,
        ILiensSystempayTransactionsPrelevementCBService liensSystempayTransactionsPrelevementCBService,
        ILotPrelevementsService lotsPrelevementsService,
        ILotVirementsService lotsVirementsService,
        IXmlSepaGeneratorService xmlSepaGeneratorService, 
        IAbonnementsService abonnementsService)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
        _systempayService = systempayService;
        _liensSystempayTransactionsCBService = liensSystempayTransactionsCBService;
        _liensSystempayTransactionsPrelevementCBService = liensSystempayTransactionsPrelevementCBService;
        _lotsPrelevementsService = lotsPrelevementsService;
        _lotsVirementsService = lotsVirementsService;
        _xmlSepaGeneratorService = xmlSepaGeneratorService;
        _abonnementsService = abonnementsService;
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

    public async Task<Transaction> SoftDeleteTransactionAsync(Guid moduleId, CancellationToken cancellationToken = default)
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
        else if (typeof(T) == typeof(TransactionPrelevementSepa))
        {
            List<TransactionPrelevementSepaEntity> transactionsEntity = await FiltreGenerique<TransactionPrelevementSepaEntity, F>(filtre, cancellationToken);
            return _mapper.Map<List<T>>(transactionsEntity);
        } 
        else
        {
            List<TransactionEntity> transactionsEntity = await FiltreGenerique<TransactionEntity, F>(filtre, cancellationToken);
            return _mapper.Map<List<T>>(transactionsEntity);
        }
    }

    private async Task<List<T>> FiltreGenerique<T, F>(F filtre, CancellationToken cancellationToken = default)
        where T : TransactionEntity
        where F : TransactionFiltre
    {
        try
        {
            static DateTimeOffset StartOfDay(DateTimeOffset d) => new DateTimeOffset(d.Date, d.Offset);
            static DateTimeOffset EndExclusiveDay(DateTimeOffset d) => new DateTimeOffset(d.Date, d.Offset).AddDays(1);

            IQueryable<T> query = _context.Transactions.OfType<T>();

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

            // TransactionDate : filtre "jour" inclusif
            if (filtre.DebutTransactionDate != null)
            {
                DateTimeOffset start = StartOfDay(filtre.DebutTransactionDate.Value);
                query = query.Where(x => x.TransactionDate.HasValue && x.TransactionDate.Value >= start);
            }

            if (filtre.FinTransactionDate != null)
            {
                DateTimeOffset endExclusive = EndExclusiveDay(filtre.FinTransactionDate.Value);
                query = query.Where(x => x.TransactionDate.HasValue && x.TransactionDate.Value < endExclusive);
            }

            if (filtre.Montant != null)
                query = query.Where(x => x.Montant == filtre.Montant);

            // Creation/Modification/Suppression : filtre "jour" sans .Date
            if (filtre.CreationDate != null)
            {
                DateTimeOffset start = StartOfDay(filtre.CreationDate.Value);
                DateTimeOffset endExclusive = start.AddDays(1);
                query = query.Where(x => x.CreationDate >= start && x.CreationDate < endExclusive);
            }

            if (filtre.ModificationDate != null)
            {
                DateTimeOffset start = StartOfDay(filtre.ModificationDate.Value);
                DateTimeOffset endExclusive = start.AddDays(1);
                query = query.Where(x => x.ModificationDate >= start && x.ModificationDate < endExclusive);
            }

            if (filtre.SuppressionDate != null)
            {
                DateTimeOffset start = StartOfDay(filtre.SuppressionDate.Value);
                DateTimeOffset endExclusive = start.AddDays(1);
                query = query.Where(x =>
                    x.SuppressionDate.HasValue &&
                    x.SuppressionDate.Value >= start &&
                    x.SuppressionDate.Value < endExclusive);
            }

            if (filtre.Libelle != null)
                query = query.Where(x => x.Libelle != null && EF.Functions.Like(x.Libelle, $"%{filtre.Libelle}%"));

            if (filtre.Devise != null)
                query = query.Where(x => x.Devise == _mapper.Map<TransactionDeviseEnum>(filtre.Devise));

            // ====== TransactionCBFiltre
            if (filtre is TransactionCBFiltre filtreCB && typeof(T) == typeof(TransactionCBEntity))
            {
                IQueryable<TransactionCBEntity> q = (IQueryable<TransactionCBEntity>)query;

                if (filtreCB.DebutExpirationDate != null)
                {
                    DateTimeOffset start = StartOfDay(filtreCB.DebutExpirationDate.Value);
                    q = q.Where(x => x.ExpirationLienDate >= start);
                }

                if (filtreCB.FinExpirationDate != null)
                {
                    DateTimeOffset endExclusive = EndExclusiveDay(filtreCB.FinExpirationDate.Value);
                    q = q.Where(x => x.ExpirationLienDate < endExclusive);
                }

                query = (IQueryable<T>)q;
            }

            // ====== TransactionVirementFiltre
            if (filtre is TransactionVirementFiltre filtreVirement && typeof(T) == typeof(TransactionVirementEntity))
            {
                IQueryable<TransactionVirementEntity> q = (IQueryable<TransactionVirementEntity>)query;

                if (filtreVirement.ClientRibId != null)
                    q = q.Where(x => x.ClientRibId == filtreVirement.ClientRibId);

                if (filtreVirement.DebutTransfertDate != null)
                {
                    DateTimeOffset start = StartOfDay(filtreVirement.DebutTransfertDate.Value);
                    q = q.Where(x => x.TransfertDate >= start);
                }

                if (filtreVirement.FinTransfertDate != null)
                {
                    DateTimeOffset endExclusive = EndExclusiveDay(filtreVirement.FinTransfertDate.Value);
                    q = q.Where(x => x.TransfertDate < endExclusive);
                }

                if (filtreVirement.DebutVirementDate != null)
                {
                    DateTimeOffset start = StartOfDay(filtreVirement.DebutVirementDate.Value);
                    q = q.Where(x => x.VirementDate >= start);
                }

                if (filtreVirement.FinVirementDate != null)
                {
                    DateTimeOffset endExclusive = EndExclusiveDay(filtreVirement.FinVirementDate.Value);
                    q = q.Where(x => x.VirementDate < endExclusive);
                }

                query = (IQueryable<T>)q;
            }

            // ====== TransactionPrelevementCBFiltre
            if (filtre is TransactionPrelevementCBFiltre filtrePrelevementCB && typeof(T) == typeof(TransactionPrelevementCBEntity))
            {
                IQueryable<TransactionPrelevementCBEntity> q = (IQueryable<TransactionPrelevementCBEntity>)query;

                if (filtrePrelevementCB.DebutPrelevementDate != null)
                {
                    DateTimeOffset start = StartOfDay(filtrePrelevementCB.DebutPrelevementDate.Value);
                    q = q.Where(x => x.PrelevementDate >= start);
                }

                if (filtrePrelevementCB.FinPrelevementDate != null)
                {
                    DateTimeOffset endExclusive = EndExclusiveDay(filtrePrelevementCB.FinPrelevementDate.Value);
                    q = q.Where(x => x.PrelevementDate < endExclusive);
                }

                query = (IQueryable<T>)q;
            }

            // ====== TransactionPrelevementSepaFiltre
            if (filtre is TransactionPrelevementSepaFiltre filtrePrelevementSepa && typeof(T) == typeof(TransactionPrelevementSepaEntity))
            {
                IQueryable<TransactionPrelevementSepaEntity> q = (IQueryable<TransactionPrelevementSepaEntity>)query;

                if (filtrePrelevementSepa.DebutPrelevementDate != null)
                {
                    DateTimeOffset start = StartOfDay(filtrePrelevementSepa.DebutPrelevementDate.Value);
                    q = q.Where(x => x.PrelevementDate >= start);
                }

                if (filtrePrelevementSepa.FinPrelevementDate != null)
                {
                    DateTimeOffset endExclusive = EndExclusiveDay(filtrePrelevementSepa.FinPrelevementDate.Value);
                    q = q.Where(x => x.PrelevementDate < endExclusive);
                }

                if (filtrePrelevementSepa.DebutTransfertDate != null)
                {
                    DateTimeOffset start = StartOfDay(filtrePrelevementSepa.DebutTransfertDate.Value);
                    q = q.Where(x => x.TransfertDate >= start);
                }

                if (filtrePrelevementSepa.FinTransfertDate != null)
                {
                    DateTimeOffset endExclusive = EndExclusiveDay(filtrePrelevementSepa.FinTransfertDate.Value);
                    q = q.Where(x => x.TransfertDate < endExclusive);
                }

                // MandatFiltre
                if (filtrePrelevementSepa.MandatFiltre != null)
                {
                    MandatFiltre mf = filtrePrelevementSepa.MandatFiltre;

                    var queryWithMandat =
                        from transaction in q
                        join mandat in _context.Mandats on transaction.HokenRibId equals mandat.HokenRibId
                        select new { transaction, mandat };

                    // InclureSupprime : si null/false => uniquement non supprimés
                    if (mf.InclureSupprime is null or false)
                        queryWithMandat = queryWithMandat.Where(t => t.mandat.EstSupprime == false);

                    // InclureNonActif : si null/false => uniquement actifs
                    // si true => on n'ajoute PAS de filtre (on inclut actifs + non actifs)
                    if (mf.InclureNonActif is null or false)
                        queryWithMandat = queryWithMandat.Where(t => t.mandat.EstActif == true);

                    if (mf.FirstPrelevement is not null and true)
                        queryWithMandat = queryWithMandat.Where(t => t.mandat.DernierPrelevementDate == null);

                    if (mf.FirstPrelevement is not null and false)
                        queryWithMandat = queryWithMandat.Where(t => t.mandat.DernierPrelevementDate != null);

                    if (!string.IsNullOrEmpty(mf.RumId))
                        queryWithMandat = queryWithMandat.Where(t => t.mandat.RumId == mf.RumId);

                    if (!string.IsNullOrEmpty(mf.ICS))
                        queryWithMandat = queryWithMandat.Where(t => t.mandat.ICS == mf.ICS);

                    if (mf.DossierId != null)
                        queryWithMandat = queryWithMandat.Where(t => t.mandat.DossierId == mf.DossierId);

                    if (mf.HokenRibId != null)
                        queryWithMandat = queryWithMandat.Where(t => t.mandat.HokenRibId == mf.HokenRibId);

                    if (mf.ClientRibId != null)
                        queryWithMandat = queryWithMandat.Where(t => t.mandat.ClientRibId == mf.ClientRibId);

                    if (mf.DebutDernierPrelevementDate != null)
                        queryWithMandat = queryWithMandat.Where(t => t.mandat.DernierPrelevementDate >= mf.DebutDernierPrelevementDate);

                    if (mf.FinDernierPrelevementDate != null)
                        queryWithMandat = queryWithMandat.Where(t => t.mandat.DernierPrelevementDate <= mf.FinDernierPrelevementDate);

                    if (mf.DebutDate != null)
                        queryWithMandat = queryWithMandat.Where(t => t.mandat.DebutDate >= mf.DebutDate);

                    if (mf.FinDate != null)
                        queryWithMandat = queryWithMandat.Where(t => t.mandat.FinDate <= mf.FinDate);

                    q = queryWithMandat.Select(t => t.transaction);
                }

                query = (IQueryable<T>)q;
            }

            return await query.ToListAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du filtrage des transactions.", ex);
        }
    }
}