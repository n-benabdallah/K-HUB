using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCompta.Models;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.CoucheCompta.Features;

public class RepartirSoldeDossierCommand : IRequest<Quittance_Transaction?>
{
    public required Guid DossierId { get; set; }
    public required Guid TransactionId { get; set; }
    public Guid? QuittanceId { get; set; }

    private class Handler : IRequestHandler<RepartirSoldeDossierCommand, Quittance_Transaction?>
    {
        private readonly IHokenDbContext _context;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;

        public Handler(IHokenDbContext context, IMapper mapper, IMediator mediator)
        {
            _context = context;
            _mapper = mapper;
            _mediator = mediator;
        }

        public async Task<Quittance_Transaction?> Handle(RepartirSoldeDossierCommand request, CancellationToken cancellationToken)
        {
            await using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction contextTransaction =
                await _context.DatabaseFacade.BeginTransactionAsync(cancellationToken);

            try
            {
                RecupererTransactionParIdQuery transactionCommand  = new() { Id = request.TransactionId };
                Transaction transaction = await _mediator.Send(transactionCommand);                

                Quittance_Transaction? res = null;

                if (request.QuittanceId == null)
                {
                    CreerQuittance_TransactionCommand creationCommand = _mapper.Map<RepartirSoldeDossierCommand, CreerQuittance_TransactionCommand>(request);
                    creationCommand.Montant = transaction.Montant;
                    res = await _mediator.Send(creationCommand, cancellationToken);
                }
                else
                {
                    RecupererQuittanceParIdQuery quittanceCommand = new() { Id = (Guid)request.QuittanceId };
                    Quittance quittance = await _mediator.Send(quittanceCommand);

                    bool valider = (transaction.Statut == TransactionStatut.Effectue);

                    if (quittance.ClientSommeTTC == transaction.Montant)
                    {
                        CreerQuittance_TransactionCommand creationCommand = _mapper.Map<RepartirSoldeDossierCommand, CreerQuittance_TransactionCommand>(request);
                        creationCommand.Montant = transaction.Montant;
                        creationCommand.AffectationDate = DateTimeOffset.Now;
                        res = await _mediator.Send(creationCommand, cancellationToken);

                        if (valider)
                        {
                            ValiderQuittanceDansEcheanceCommand validerQuittanceDansEcheanceCommand = new() { QuittanceId = quittance.Id };
                            _ = await _mediator.Send(validerQuittanceDansEcheanceCommand);
                        }
                    }
                    else if (quittance.ClientSommeTTC < transaction.Montant)
                    {
                        CreerQuittance_TransactionCommand creationCommand = _mapper.Map<RepartirSoldeDossierCommand, CreerQuittance_TransactionCommand>(request);
                        creationCommand.Montant = quittance.ClientSommeTTC;
                        creationCommand.AffectationDate = DateTimeOffset.Now;
                        res = await _mediator.Send(creationCommand, cancellationToken);

                        creationCommand.Montant = transaction.Montant - quittance.ClientSommeTTC;
                        creationCommand.QuittanceId = null;
                        creationCommand.AffectationDate = null;
                        _ = await _mediator.Send(creationCommand, cancellationToken);

                        if (valider)
                        {
                            ValiderQuittanceDansEcheanceCommand validerQuittanceDansEcheanceCommand = new() { QuittanceId = quittance.Id };
                            _ = await _mediator.Send(validerQuittanceDansEcheanceCommand);
                        }
                    }
                    else if (quittance.ClientSommeTTC > transaction.Montant)
                    {
                        Quittance_TransactionFiltre filtreQT = new Quittance_TransactionFiltre() { DossierId = request.DossierId };
                        FiltrerQuittances_TransactionsQuery filtreQTCommand = new() { Filtre = filtreQT };
                        List<Quittance_Transaction> listeQT = await _mediator.Send(filtreQTCommand, cancellationToken);
                        listeQT = listeQT.FindAll(e => e.QuittanceId == null);

                        float newSolde = transaction.Montant;
                        int i = 0;
                        while (newSolde < quittance.ClientSommeTTC && i < listeQT.Count())
                        {
                            newSolde += listeQT[i].Montant;
                            i+=1;
                        }

                        if (newSolde >= quittance.ClientSommeTTC)
                        {
                            CreerQuittance_TransactionCommand creationCommand = _mapper.Map<RepartirSoldeDossierCommand, CreerQuittance_TransactionCommand>(request);
                            creationCommand.Montant = transaction.Montant;
                            creationCommand.AffectationDate = DateTimeOffset.Now;
                            res = await _mediator.Send(creationCommand, cancellationToken);

                            for (int j = 0; j < i - 1; j++)
                            {
                                ModifierQuittance_TransactionCommand modificationCommand = new() { Quittance_Transaction = listeQT[j] };
                                modificationCommand.Quittance_Transaction.QuittanceId = request.QuittanceId;
                                modificationCommand.Quittance_Transaction.AffectationDate = DateTimeOffset.Now;
                                _ = await _mediator.Send(modificationCommand, cancellationToken);

                                RecupererTransactionParIdQuery recupererTransactionQuittanceCommand = new() { Id = listeQT[j].TransactionId };
                                Transaction transactionQuittance = await _mediator.Send(recupererTransactionQuittanceCommand);

                                if (transactionQuittance.Statut != TransactionStatut.Effectue)
                                {
                                    valider = false;
                                }
                            }

                            if (newSolde == quittance.ClientSommeTTC)
                            {
                                ModifierQuittance_TransactionCommand modificationCommand = new() { Quittance_Transaction = listeQT[i - 1] };
                                modificationCommand.Quittance_Transaction.QuittanceId = request.QuittanceId;
                                modificationCommand.Quittance_Transaction.AffectationDate = DateTimeOffset.Now;
                                _ = await _mediator.Send(modificationCommand, cancellationToken);
                            } 
                            else
                            {
                                ModifierQuittance_TransactionCommand modificationCommand = new() { Quittance_Transaction = listeQT[i - 1] };
                                modificationCommand.Quittance_Transaction.QuittanceId = request.QuittanceId;
                                modificationCommand.Quittance_Transaction.AffectationDate = DateTimeOffset.Now;
                                modificationCommand.Quittance_Transaction.Montant = listeQT[i - 1].Montant - (newSolde - quittance.ClientSommeTTC);
                                _ = await _mediator.Send(modificationCommand, cancellationToken);

                                creationCommand = new()
                                {
                                    DossierId = request.DossierId,
                                    TransactionId = listeQT[i - 1].TransactionId,
                                    QuittanceId = null,
                                    Montant = newSolde - quittance.ClientSommeTTC,
                                    AffectationDate = null
                                };
                                _ = await _mediator.Send(creationCommand, cancellationToken);
                            }

                            if (valider)
                            {
                                ValiderQuittanceDansEcheanceCommand validerQuittanceDansEcheanceCommand = new() { QuittanceId = quittance.Id };
                                _ = await _mediator.Send(validerQuittanceDansEcheanceCommand);
                            }
                        }
                        else
                        {
                            CreerQuittance_TransactionCommand creationCommand = new()
                            {
                                DossierId = request.DossierId,
                                TransactionId = transaction.ModuleId,
                                QuittanceId = null,
                                Montant = transaction.Montant,
                                AffectationDate = null
                            };
                            res = await _mediator.Send(creationCommand, cancellationToken);
                        }
                    }
                }

                _ = await _context.SaveChangesAsync(cancellationToken);

                await contextTransaction.CommitAsync(cancellationToken);

                return res;                
            }
            catch (Exception ex)
            {
                await contextTransaction.RollbackAsync(cancellationToken);
                throw new Exception(ex.Message);
            }
        }
    }
}