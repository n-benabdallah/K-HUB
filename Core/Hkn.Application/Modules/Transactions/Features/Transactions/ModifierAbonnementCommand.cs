using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class ModifierAbonnementCommand : IRequest<Abonnement>
{
    public required Abonnement Abonnement { get; set; }

    private class Handler : IRequestHandler<ModifierAbonnementCommand, Abonnement>
    {
        private readonly IAbonnementsService _abonnementsServices;
        private readonly IHokenDbContext _context;

        public Handler(IAbonnementsService abonnementsService, IHokenDbContext context)
        {
            _abonnementsServices = abonnementsService;
            _context = context;
        }

        public async Task<Abonnement> Handle(ModifierAbonnementCommand request, CancellationToken cancellationToken)
        {
            Abonnement abonnement = await _abonnementsServices
                .UpdateSubscriptionAsync(
                    request.Abonnement,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return abonnement;
        }
    }
}