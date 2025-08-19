using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCompta.Enums;
using Hkn.Application.CoucheCompta.Interfaces;
using Hkn.Application.CoucheCompta.Models;
using MediatR;

namespace Hkn.Application.CoucheCompta.Features;

public class PayerPartiellementEcheanceCommand : IRequest<Echeance>
{
    public required Guid EcheanceId { get; set; }
    public required float Montant { get; set; }

    private class Handler : IRequestHandler<PayerPartiellementEcheanceCommand, Echeance>
    {
        private readonly IComptaService _comptaServices;
        private readonly IHokenDbContext _context;

        public Handler(IComptaService comptaService, IHokenDbContext context)
        {
            _comptaServices = comptaService;
            _context = context;
        }

        public async Task<Echeance> Handle(PayerPartiellementEcheanceCommand request, CancellationToken cancellationToken)
        {
            try
            {
                Echeance echeanceDto = await _comptaServices
                    .GetEcheanceByIdAsync(
                        request.EcheanceId,
                        cancellationToken);

                echeanceDto.RestantDu -= request.Montant;

                if (echeanceDto.RestantDu == 0)
                {
                    echeanceDto.Statut = EcheanceStatut.Paye;
                }

                Echeance echeance = await _comptaServices
                    .UpdateEcheanceAsync(
                        echeanceDto,
                        cancellationToken);

                _ = await _context.SaveChangesAsync(cancellationToken);

                return echeance;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
