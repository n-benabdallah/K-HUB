using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features.Mandats;

public class DesactiverMandatCommand : IRequest<Mandat>
{
    public required Guid MandatId { get; set; }

    public class Handler : IRequestHandler<DesactiverMandatCommand, Mandat>
    {
        private readonly IMandatsService _mandatsServices;
        private readonly IHokenDbContext _context;

        public Handler(IMandatsService mandatsService, IHokenDbContext context)
        {
            _mandatsServices = mandatsService;
            _context = context;
        }

        public async Task<Mandat> Handle(DesactiverMandatCommand request, CancellationToken cancellationToken)
        {
            try
            {
                Mandat mandat = await _mandatsServices
                .DeactivateMandatAsync(
                    request.MandatId,
                cancellationToken);

                _ = await _context.SaveChangesAsync(cancellationToken);

                return mandat;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

    }
}
