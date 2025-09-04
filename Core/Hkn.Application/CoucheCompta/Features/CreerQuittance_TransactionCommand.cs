using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCompta.Interfaces;
using Hkn.Application.CoucheCompta.Models;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.CoucheCompta.Features;

public class CreerQuittance_TransactionCommand : IRequest<Quittance_Transaction>
{
    public required Guid DossierId { get; set; }
    public required Guid TransactionId { get; set; }
    public Guid? QuittanceId { get; set; }
    public required float Montant { get; set; }
    public DateTimeOffset? AffectationDate { get; set; }

    private class Handler : IRequestHandler<CreerQuittance_TransactionCommand, Quittance_Transaction>
    {
        private readonly IComptaService _comptaServices;
        private readonly ITransactionsService _transactionsServices;
        private readonly IHokenDbContext _context;
        private readonly IMapper _mapper;

        public Handler(IComptaService comptaService, ITransactionsService transactionsService, IHokenDbContext context, IMapper mapper)
        {
            _comptaServices = comptaService;
            _transactionsServices = transactionsService;
            _context = context;
            _mapper = mapper;
        }

        public async Task<Quittance_Transaction> Handle(CreerQuittance_TransactionCommand request, CancellationToken cancellationToken)
        {
            try
            {
                if (request.QuittanceId != null)
                {
                    // Récupérer la liste des transactions
                    Quittance_TransactionFiltre filtreQT = new Quittance_TransactionFiltre() { QuittanceId = request.QuittanceId };
                    List<Quittance_Transaction> quittances_transactions = await _comptaServices
                        .FilterQuittances_TransactionsAsync(
                            filtreQT,
                            cancellationToken);

                    // Calcul de la somme des transactions associées à la quittance
                    float sommeTransactions = 0;

                    foreach (Quittance_Transaction qt in quittances_transactions)
                    {
                        Transaction transaction = await _transactionsServices
                            .GetTransactionByIdAsync(
                                qt.TransactionId,
                                cancellationToken);

                        if (!transaction.EstSupprime && transaction.Statut is TransactionStatut.Attente or TransactionStatut.Effectue or TransactionStatut.Transfere)
                        {
                            sommeTransactions += qt.Montant;
                        }
                    }

                    Quittance quittance = await _comptaServices
                        .GetQuittanceByIdAsync(
                            (Guid)request.QuittanceId,
                            cancellationToken);

                    if (sommeTransactions + request.Montant > quittance.ClientSommeTTC)
                    {
                        throw new Exception("Les transactions associées à une quittance ne peuvent pas dépasser sa somme totale");
                    }
                }

                Quittance_Transaction dtoQuittance_Transaction = _mapper.Map<Quittance_Transaction>(request);

                Quittance_Transaction quittance_transaction = await _comptaServices
                    .CreateQuittance_TransactionAsync(
                        dtoQuittance_Transaction,
                        cancellationToken);

                _ = await _context.SaveChangesAsync(cancellationToken);

                return quittance_transaction;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}