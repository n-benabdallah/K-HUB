using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCompta.Enums;
using Hkn.Application.CoucheCompta.Interfaces;
using Hkn.Application.CoucheCompta.Models;
using MediatR;

namespace Hkn.Application.CoucheCompta.Features;

public class ValiderQuittanceCommand : IRequest<Quittance>
{
    public required Guid QuittanceId { get; set; } 

    private class Handler : IRequestHandler<ValiderQuittanceCommand, Quittance>
    {
        private readonly IComptaService _comptaServices;
        private readonly IHokenDbContext _context;

        public Handler(IComptaService comptaService, IHokenDbContext context)
        {
            _comptaServices = comptaService;
            _context = context;
        }

        public async Task<Quittance> Handle(ValiderQuittanceCommand request, CancellationToken cancellationToken)
        {
            try
            {
                Quittance dtoQuittance = await _comptaServices
                    .GetQuittanceByIdAsync(
                        request.QuittanceId,
                        cancellationToken);

                dtoQuittance.Statut = QuittanceStatut.Paye;

                Quittance quittance = await _comptaServices
                    .UpdateQuittanceAsync(
                        dtoQuittance,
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
