using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class RestaurerAgenceCommand : IRequest<Agence>
{
    public required Guid Id { get; set; }

    private class Handler : IRequestHandler<RestaurerAgenceCommand, Agence>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<Agence> Handle(RestaurerAgenceCommand request, CancellationToken cancellationToken)
        {
            Agence agenceDto = await _courtiersServices
                 .GetAgenceIdAsync(
                     request.Id,
                     cancellationToken
                 );

            Agence agence = await _courtiersServices
                .SoftRestoreAgenceAsync(
                    agenceDto,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return agence;
        }
    }
}