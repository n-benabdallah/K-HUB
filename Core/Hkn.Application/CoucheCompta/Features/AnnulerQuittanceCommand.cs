using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCompta.Enums;
using Hkn.Application.CoucheCompta.Interfaces;
using Hkn.Application.CoucheCompta.Models;
using MediatR;

namespace Hkn.Application.CoucheCompta.Features;

public class AnnulerQuittanceCommand : IRequest<Quittance>
{
    public required Guid QuittanceId { get; set; }

    private class Handler : IRequestHandler<AnnulerQuittanceCommand, Quittance>
    {
        private readonly IComptaService _comptaServices;
        private readonly IHokenDbContext _context;

        public Handler(IComptaService comptaService, IHokenDbContext context)
        {
            _comptaServices = comptaService;
            _context = context;
        }

        public async Task<Quittance> Handle(AnnulerQuittanceCommand request, CancellationToken cancellationToken)
        {
            try
            {
                Quittance quittanceDto = await _comptaServices
                    .GetQuittanceByIdAsync(
                        request.QuittanceId,
                        cancellationToken);

                quittanceDto.Statut = QuittanceStatut.Annule;

                Quittance quittance = await _comptaServices
                    .UpdateQuittanceAsync(
                        quittanceDto,
                        cancellationToken);

                _ = await _context.SaveChangesAsync();

                return quittance;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}