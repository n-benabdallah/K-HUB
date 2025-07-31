using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features.Mandats;

public class ModifierMandatCommand : IRequest<Mandat>
{
    public required Mandat Mandat { get; set; }

    private class Handler : IRequestHandler<ModifierMandatCommand, Mandat>
    {
        private readonly IMandatsService _mandatsServices;
        private readonly ITransactionsRibService _transactionsRibServices;
        private readonly IHokenDbContext _context;

        public Handler(IMandatsService mandatsService, ITransactionsRibService transactionsRibService, IHokenDbContext context)
        {
            _mandatsServices = mandatsService;
            _transactionsRibServices = transactionsRibService;
            _context = context;
        }

        public async Task<Mandat> Handle(ModifierMandatCommand request, CancellationToken cancellationToken)
        {
            // TODO : vérifier l'existence du dossierId

            _ = await _transactionsRibServices.GetTransactionRibByIdAsync(request.Mandat.HokenRibId, cancellationToken);

            _ = await _transactionsRibServices.GetTransactionRibByIdAsync(request.Mandat.ClientRibId, cancellationToken);

            Mandat mandat = await _mandatsServices
                .UpdateMandatAsync(
                    request.Mandat,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return mandat;
        }
    }
}
