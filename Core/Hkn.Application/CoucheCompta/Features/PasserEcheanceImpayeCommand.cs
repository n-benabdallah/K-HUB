using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCompta.Enums;
using Hkn.Application.CoucheCompta.Interfaces;
using Hkn.Application.CoucheCompta.Models;
using MediatR;

namespace Hkn.Application.CoucheCompta.Features;

public class PasserEcheanceImpayeCommand : IRequest<Echeance>
{
    public required Guid EcheanceId { get; set; }

    private class Handler : IRequestHandler<PasserEcheanceImpayeCommand, Echeance>
    {
        private readonly IComptaService _comptaServices;
        private readonly IHokenDbContext _context;

        public Handler(IComptaService comptaService, IHokenDbContext context)
        {
            _comptaServices = comptaService;
            _context = context;
        }

        public async Task<Echeance> Handle(PasserEcheanceImpayeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                Echeance echeanceDto = await _comptaServices
                    .GetEcheanceByIdAsync(
                        request.EcheanceId,
                        cancellationToken);

                echeanceDto.Statut = EcheanceStatut.Impaye;

                Echeance echeance = await _comptaServices
                    .UpdateEcheanceAsync(
                        echeanceDto,
                        cancellationToken);

                _ = await _context.SaveChangesAsync();

                return echeance;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}