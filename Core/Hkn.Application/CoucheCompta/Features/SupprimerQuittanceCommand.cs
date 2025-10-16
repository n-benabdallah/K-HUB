using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCompta.Interfaces;
using Hkn.Application.CoucheCompta.Models;
using MediatR;

namespace Hkn.Application.CoucheCompta.Features;

public class SupprimerQuittanceCommand : IRequest<Quittance>
{
    public required Guid QuittanceId { get; set; }
    public Guid SuppressionToken { get; set; } = Guid.NewGuid();

    private class Handler : IRequestHandler<SupprimerQuittanceCommand, Quittance>
    {
        private readonly IComptaService _comptaServices;
        private readonly IHokenDbContext _context;

        public Handler(IComptaService comptaService, IHokenDbContext context)
        {
            _comptaServices = comptaService;
            _context = context;
        }

        public async Task<Quittance> Handle(SupprimerQuittanceCommand request, CancellationToken cancellationToken)
        {
            Quittance quittance = await _comptaServices
                    .GetQuittanceByIdAsync(
                        request.QuittanceId,
                        cancellationToken);

            Echeance echeance = await _comptaServices
                    .GetEcheanceByIdAsync(
                        quittance.EcheanceId,
                        cancellationToken);

            echeance.MontantTotal -= quittance.ClientSommeTTC;
            echeance.RestantDu -= quittance.ClientSommeTTC;

            _ = await _comptaServices
                .UpdateEcheanceAsync(
                    echeance,
                    cancellationToken);

            quittance = await _comptaServices
                .SoftDeleteQuittanceAsync(
                    request.QuittanceId,
                    request.SuppressionToken,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return quittance;
        }
    }
}