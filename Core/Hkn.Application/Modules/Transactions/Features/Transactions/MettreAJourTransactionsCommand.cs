using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCompta.Features;
using Hkn.Application.CoucheCompta.Models;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class MettreAJourTransactionsCommand : IRequest<bool>
{
    public required List<Guid> Ids { get; set; }

    private class Handler : IRequestHandler<MettreAJourTransactionsCommand, bool>
    {
        private readonly ITransactionsService _transactionsServices;
        private readonly IHokenDbContext _context;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;

        public Handler(ITransactionsService transactionsService, IHokenDbContext context, IMapper mapper, IMediator mediator)
        {
            _transactionsServices = transactionsService;
            _context = context;
            _mapper = mapper;
            _mediator = mediator;
        }

        public async Task<bool> Handle(MettreAJourTransactionsCommand request, CancellationToken cancellationToken)
        {
            try
            {
                //await _transactionsServices
                //    .UpdateTransactionsStatusAsync(
                //        request.Ids,
                //        cancellationToken);

                foreach (Guid id in request.Ids)
                {
                    TransactionCB transCB = await _transactionsServices.GetTransactionCBByIdAsync(id);

                    bool existInSystempay = await _transactionsServices.CheckIfExistInSystempayAsync(transCB.ModuleId);
                    if (existInSystempay)
                    {
                        TransactionStatut statut = await _transactionsServices.GetSystempayStatutAsync(transCB);

                        if (statut == TransactionStatut.Effectue)
                        {
                            ValiderTransactionDansQuittanceCommand validationCommand = new() { TransactionId = transCB.ModuleId };
                            Transaction trans = await _mediator.Send(validationCommand, cancellationToken);
                        }
                        else if (statut is TransactionStatut.Expire or TransactionStatut.Annule)
                        {
                            transCB.Statut = statut;
                            _ = await _transactionsServices.UpdateTransactionAsync(transCB);

                            //Quittance_TransactionFiltre qtFiltre = new() { TransactionId = transCB.ModuleId };
                            //FiltrerQuittances_TransactionsQuery filterCommand = new() { Filtre = qtFiltre };
                            //List<Quittance_Transaction> qtListeByTransId = await _mediator.Send(filterCommand, cancellationToken);

                            //foreach (Quittance_Transaction qtByTransId in qtListeByTransId)
                            //{
                            //    SupprimerQuittance_TransactionCommand supprimerCommand = new() { Id = qtByTransId.Id };
                            //    _ = await _mediator.Send(supprimerCommand, cancellationToken);
                            //}

                            Quittance_TransactionFiltre qtFiltre = new() { TransactionId = transCB.ModuleId };
                            FiltrerQuittances_TransactionsQuery filterCommand = new() { Filtre = qtFiltre };
                            List<Quittance_Transaction> qtListeByTransId = await _mediator.Send(filterCommand, cancellationToken);

                            foreach (Quittance_Transaction qtByTransId in qtListeByTransId)
                            {
                                if (qtByTransId.QuittanceId != null)
                                {
                                    qtFiltre = new() { QuittanceId = qtByTransId.QuittanceId };
                                    filterCommand = new() { Filtre = qtFiltre };
                                    List<Quittance_Transaction> qtListeByQuittId = await _mediator.Send(filterCommand, cancellationToken);

                                    foreach (Quittance_Transaction qtByQuittId in qtListeByQuittId)
                                    {
                                        qtByQuittId.QuittanceId = null;
                                        qtByQuittId.AffectationDate = null;
                                        ModifierQuittance_TransactionCommand modifierQTCommand = new() { Quittance_Transaction = qtByQuittId };
                                        _ = await _mediator.Send(modifierQTCommand, cancellationToken);
                                    }
                                }

                                SupprimerQuittance_TransactionCommand supprimerCommand = new() { Id = qtByTransId.Id };
                                _ = await _mediator.Send(supprimerCommand, cancellationToken);
                            }
                        }
                    }
                    else
                    {
                        transCB.Statut = TransactionStatut.Expire;
                        _ = await _transactionsServices.UpdateTransactionAsync(transCB);

                        Quittance_TransactionFiltre qtFiltre = new() { TransactionId = transCB.ModuleId };
                        FiltrerQuittances_TransactionsQuery filterCommand = new() { Filtre = qtFiltre };
                        List<Quittance_Transaction> qtListeByTransId = await _mediator.Send(filterCommand, cancellationToken);

                        foreach (Quittance_Transaction qtByTransId in qtListeByTransId)
                        {
                            if (qtByTransId.QuittanceId != null)
                            {
                                qtFiltre = new() { QuittanceId = qtByTransId.QuittanceId };
                                filterCommand = new() { Filtre = qtFiltre };
                                List<Quittance_Transaction> qtListeByQuittId = await _mediator.Send(filterCommand, cancellationToken);

                                foreach (Quittance_Transaction qtByQuittId in qtListeByQuittId)
                                {
                                    qtByQuittId.QuittanceId = null;
                                    qtByQuittId.AffectationDate = null;
                                    ModifierQuittance_TransactionCommand modifierQTCommand = new() { Quittance_Transaction = qtByQuittId };
                                    _ = await _mediator.Send(modifierQTCommand, cancellationToken);
                                }
                            }

                            SupprimerQuittance_TransactionCommand supprimerCommand = new() { Id = qtByTransId.Id };
                            _ = await _mediator.Send(supprimerCommand, cancellationToken);
                        }
                    }
                }

                _ = await _context.SaveChangesAsync(cancellationToken);

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}