using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCompta.Interfaces;
using Hkn.Application.CoucheCompta.Models;
using MediatR;

namespace Hkn.Application.CoucheCompta.Features;

public class ModifierQuittanceCommand : IRequest<Quittance>
{
    public required Quittance Quittance { get; set; }

    private class Handler : IRequestHandler<ModifierQuittanceCommand, Quittance>
    {
        private readonly IComptaService _comptaServices;
        private readonly IHokenDbContext _context;

        public Handler(IComptaService comptaService, IHokenDbContext context)
        {
            _comptaServices = comptaService;
            _context = context;
        }

        public async Task<Quittance> Handle(ModifierQuittanceCommand request, CancellationToken cancellationToken)
        {
            try
            {
                Quittance oldQuittance = await _comptaServices
                    .GetQuittanceByIdAsync(
                        request.Quittance.Id,
                        cancellationToken);

                float difference = request.Quittance.ClientSommeTTC - oldQuittance.ClientSommeTTC;

                if (difference != 0)
                {
                    Echeance echeance = await _comptaServices
                        .GetEcheanceByIdAsync(
                            request.Quittance.EcheanceId, 
                            cancellationToken);

                    echeance.MontantTotal += difference;
                    echeance.RestantDu += difference;

                    _ = await _comptaServices
                        .UpdateEcheanceAsync(
                            echeance, 
                            cancellationToken);
                }

                Quittance quittance = await _comptaServices
                    .UpdateQuittanceAsync(
                        request.Quittance,
                        cancellationToken);

                _ = await _context.SaveChangesAsync(cancellationToken);

                return quittance;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}