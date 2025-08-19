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
