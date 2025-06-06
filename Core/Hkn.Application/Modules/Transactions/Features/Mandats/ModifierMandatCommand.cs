using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features.Mandats;

public class ModifierMandatCommand : IRequest<Mandat>
{
    public required Mandat Mandat { get; set; }

    private class Handler : IRequestHandler<ModifierMandatCommand, Mandat>
    {
        private readonly IMandatsService _mandatsServices;
        private readonly IHokenDbContext _context;

        public Handler(IMandatsService mandatsService, IHokenDbContext context)
        {
            _mandatsServices = mandatsService;
            _context = context;
        }

        public async Task<Mandat> Handle(ModifierMandatCommand request, CancellationToken cancellationToken)
        {
            Mandat mandat = await _mandatsServices
                .UpdateMandatAsync(
                    request.Mandat,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return mandat;
        }
    }
}
