using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class RenseignerAbonnementCBInfosCommand : IRequest<Abonnement>
{
    public Guid TransactionId { get; set; }

    private class Handler : IRequestHandler<RenseignerAbonnementCBInfosCommand, Abonnement>
    {
        private readonly IAbonnementsService _abonnementsServices;
        private readonly ICBInfosService _cbInfosServices;
        private readonly ITransactionsService _transactionsServices;
        private readonly IHokenDbContext _context;
        private readonly IMapper _mapper;

        public Handler(IAbonnementsService abonnementsService, ICBInfosService cbInfosService, ITransactionsService transactionsService, IHokenDbContext context, IMapper mapper)
        {
            _abonnementsServices = abonnementsService;
            _cbInfosServices = cbInfosService;
            _transactionsServices = transactionsService;
            _context = context;
            _mapper = mapper;
        }

        public async Task<Abonnement> Handle(RenseignerAbonnementCBInfosCommand request, CancellationToken cancellationToken)
        {
            CBInfos cbInfosDto = await _cbInfosServices
                .GetCBInfosByTransactionIdAsync(
                    request.TransactionId,
                    cancellationToken);

            CBInfos cbInfos = await _cbInfosServices
                .CreateCBInfosAsync(
                    cbInfosDto,
                    cancellationToken);

            TransactionPrelevementCB transaction = await _transactionsServices
                .GetTransactionPrelevementCBByIdAsync(
                    request.TransactionId,
                    cancellationToken);

            if (transaction == null || transaction.AbonnementId == null)
            {
                throw new ArgumentNullException();
            }

            Abonnement abonnement = await _abonnementsServices
                .GetAbonnementByIdAsync(
                    (Guid)transaction.AbonnementId,
                    cancellationToken);

            abonnement.CBInfosId = cbInfos.Id;

            Abonnement newAbonnement = await _abonnementsServices
                .UpdateAbonnementAsync(
                    abonnement,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return newAbonnement;
        }
    }
}
