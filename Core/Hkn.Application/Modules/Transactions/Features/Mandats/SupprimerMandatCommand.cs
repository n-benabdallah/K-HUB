using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Mandats.Features.Mandats;

public class SupprimerMandatCommand : IRequest<Mandat>
{
    public required Guid Id { get; set; }
    public Guid SuppressionToken { get; set; } = Guid.NewGuid();

    private class Handler : IRequestHandler<SupprimerMandatCommand, Mandat>
    {
        private readonly IMandatsService _mandatsServices;
        private readonly IHokenDbContext _context;

        public Handler(IMandatsService mandatsService, IHokenDbContext context)
        {
            _mandatsServices = mandatsService;
            _context = context;
        }

        public async Task<Mandat> Handle(SupprimerMandatCommand request, CancellationToken cancellationToken)
        {
            Mandat mandat = await _mandatsServices
                .SoftDeleteMandatAsync(
                    request.Id,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return mandat;
        }
    }
}