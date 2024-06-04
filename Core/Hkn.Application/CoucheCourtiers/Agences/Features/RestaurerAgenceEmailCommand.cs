using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class RestaurerAgenceEmailCommand : IRequest<AgenceEmail>
{
    public required Guid EmailId { get; set; }

    private class Handler : IRequestHandler<RestaurerAgenceEmailCommand, AgenceEmail>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<AgenceEmail> Handle(RestaurerAgenceEmailCommand request, CancellationToken cancellationToken)
        {
            AgenceEmail email = await _courtiersServices
                .SoftRestoreEmailAsync(
                    request.EmailId,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return email;
        }
    }
}