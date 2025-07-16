using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Abonnements.Features.Abonnements;

public class AnnulerAbonnementCommand : IRequest<Abonnement>
{
    public required Guid Id { get; set; }

    private class Handler : IRequestHandler<AnnulerAbonnementCommand, Abonnement>
    {
        private readonly IAbonnementsService _abonnementsServices;
        private readonly IHokenDbContext _context;

        public Handler(IAbonnementsService abonnementsService, IHokenDbContext context)
        {
            _abonnementsServices = abonnementsService;
            _context = context;
        }

        public async Task<Abonnement> Handle(AnnulerAbonnementCommand request, CancellationToken cancellationToken)
        {
            Abonnement abonnement = await _abonnementsServices
                .CancelAbonnementAsync(
                    request.Id,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return abonnement;
        }
    }
}
