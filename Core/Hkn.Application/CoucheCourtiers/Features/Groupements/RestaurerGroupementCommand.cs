using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Groupements;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Groupements;
public class RestaurerGroupementCommand : IRequest<Groupement>
{
    public required Guid Id { get; set; }

    private class Handler : IRequestHandler<RestaurerGroupementCommand, Groupement>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<Groupement> Handle(RestaurerGroupementCommand request, CancellationToken cancellationToken)
        {
            Groupement groupement = await _courtiersServices
                .SoftRestoreGroupementAsync(
                    request.Id,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return groupement;
        }
    }
}