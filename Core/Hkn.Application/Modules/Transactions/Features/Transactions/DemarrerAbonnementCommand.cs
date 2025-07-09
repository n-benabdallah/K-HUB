using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class DemarrerAbonnementCommand : IRequest<Abonnement>
{
    public Guid Id { get; set; }

    private class Handler : IRequestHandler<DemarrerAbonnementCommand, Abonnement>
    {
        private readonly IAbonnementsService _abonnementsServices;
        private readonly IHokenDbContext _context;

        public Handler(IAbonnementsService abonnementsService, IHokenDbContext context, IMapper mapper)
        {
            _abonnementsServices = abonnementsService;
            _context = context;
        }

        public async Task<Abonnement> Handle(DemarrerAbonnementCommand request, CancellationToken cancellationToken)
        {
            Abonnement abonnementDto = await _abonnementsServices
                .GetAbonnementByIdAsync(
                    request.Id,
                    cancellationToken);

            Abonnement abonnement = await _abonnementsServices
                .StartAbonnementAsync(
                    abonnementDto,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return abonnement;
        }
    }
}