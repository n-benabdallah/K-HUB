using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCompta.Interfaces;
using Hkn.Application.CoucheCompta.Models;
using MediatR;

namespace Hkn.Application.CoucheCompta.Features;

public class SupprimerEcheanceCommand : IRequest<Echeance>
{
    public required Guid EcheanceId { get; set; }
    public Guid SuppressionToken { get; set; } = Guid.NewGuid();

    private class Handler : IRequestHandler<SupprimerEcheanceCommand, Echeance>
    {
        private readonly IComptaService _comptaServices;
        private readonly IHokenDbContext _context;

        public Handler(IComptaService comptaService, IHokenDbContext context)
        {
            _comptaServices = comptaService;
            _context = context;
        }

        public async Task<Echeance> Handle(SupprimerEcheanceCommand request, CancellationToken cancellationToken)
        {
            Echeance echeance = await _comptaServices
                .SoftDeleteEcheanceAsync(
                    request.EcheanceId,
                    request.SuppressionToken,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return echeance;
        }
    }
}