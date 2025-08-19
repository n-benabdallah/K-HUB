using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCompta.Interfaces;
using Hkn.Application.CoucheCompta.Models;
using MediatR;

namespace Hkn.Application.CoucheCompta.Features;

public class SuspendreGarantieEcheanceCommand : IRequest<Echeance>
{
    public required Guid EcheanceId { get; set; }

    private class Handler : IRequestHandler<SuspendreGarantieEcheanceCommand, Echeance>
    {
        private readonly IComptaService _comptaServices;
        private readonly IHokenDbContext _context;

        public Handler(IComptaService comptaService, IHokenDbContext context)
        {
            _comptaServices = comptaService;
            _context = context;
        }

        public async Task<Echeance> Handle(SuspendreGarantieEcheanceCommand request, CancellationToken cancellationToken)
        {
            try
            {
                Echeance echeanceDto = await _comptaServices
                    .GetEcheanceByIdAsync(
                        request.EcheanceId,
                        cancellationToken);

                echeanceDto.SUSPDate = DateTimeOffset.Now;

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
