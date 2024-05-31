using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class RestaurerEmailCommand : IRequest<AgenceEmail>
{
    public required Guid EmailId { get; set; }

    private class Handler : IRequestHandler<RestaurerEmailCommand, AgenceEmail>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<AgenceEmail> Handle(RestaurerEmailCommand request, CancellationToken cancellationToken)
        {
            AgenceEmail dtoEmail = await _courtiersServices
                 .GetEmailIdAsync(
                     request.EmailId,
                     cancellationToken
                 );

            AgenceEmail email = await _courtiersServices
                .SoftRestoreEmailAsync(
                    dtoEmail,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return email;
        }
    }
}