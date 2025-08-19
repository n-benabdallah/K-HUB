using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCompta.Enums;
using Hkn.Application.CoucheCompta.Interfaces;
using Hkn.Application.CoucheCompta.Models;
using MediatR;

namespace Hkn.Application.CoucheCompta.Features;

public class BloquerEcheanceCommand : IRequest<Echeance>
{
    public required Guid EcheanceId { get; set; }

    private class Handler : IRequestHandler<BloquerEcheanceCommand, Echeance>
    {
        private readonly IComptaService _comptaServices;
        private readonly IHokenDbContext _context;

        public Handler(IComptaService comptaService, IHokenDbContext context)
        {
            _comptaServices = comptaService;
            _context = context;
        }

        public async Task<Echeance> Handle(BloquerEcheanceCommand request, CancellationToken cancellationToken)
        {
            try
            {
                Echeance echeanceDto = await _comptaServices
                    .GetEcheanceByIdAsync(
                        request.EcheanceId,
                        cancellationToken);

                echeanceDto.Statut = EcheanceStatut.Bloque;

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
