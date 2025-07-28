using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class ModifierTransactionPrelevementCBCommand : IRequest<TransactionPrelevementCB>
{
    public required TransactionPrelevementCB Transaction { get; set; }

    private class Handler : IRequestHandler<ModifierTransactionPrelevementCBCommand, TransactionPrelevementCB>
    {
        private readonly ITransactionsService _transactionsServices;
        private readonly IHokenDbContext _context;

        public Handler(ITransactionsService transactionsService, IHokenDbContext context)
        {
            _transactionsServices = transactionsService;
            _context = context;
        }

        public async Task<TransactionPrelevementCB> Handle(ModifierTransactionPrelevementCBCommand request, CancellationToken cancellationToken)
        {
            TransactionPrelevementCB dto = request.Transaction;

            TransactionPrelevementCB transaction = await _transactionsServices
                .UpdateTransactionPrelevementCBAsync(
                    dto,
                    cancellationToken);

            //if (dto.AbonnementId != null)
            //{
            //    Abonnement dtoAbonnement = await _abonnementsService
            //        .GetAbonnementByIdAsync(
            //            (Guid)dto.AbonnementId,
            //            cancellationToken);

            //    dtoAbonnement.MontantInitial = dto.Montant;

            //    await _abonnementsService
            //        .UpdateAbonnementAsync(
            //            dtoAbonnement,
            //            cancellationToken);
            //}

            _ = await _context.SaveChangesAsync(cancellationToken);

            return transaction;
        }
    }
}
