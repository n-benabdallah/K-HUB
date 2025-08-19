using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCompta.Interfaces;
using Hkn.Application.CoucheCompta.Models;
using MediatR;

namespace Hkn.Application.CoucheCompta.Features;

public class ModifierEcheanceCommand : IRequest<Echeance>
{
    public required Echeance Echeance { get; set; }

    private class Handler : IRequestHandler<ModifierEcheanceCommand, Echeance>
    {
        private readonly IComptaService _comptaServices;
        private readonly IHokenDbContext _context;

        public Handler(IComptaService comptaService, IHokenDbContext context)
        {
            _comptaServices = comptaService;
            _context = context;
        }

        public async Task<Echeance> Handle(ModifierEcheanceCommand request, CancellationToken cancellationToken)
        {
            try
            {
                Echeance echeance = await _comptaServices
                    .UpdateEcheanceAsync(
                        request.Echeance,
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