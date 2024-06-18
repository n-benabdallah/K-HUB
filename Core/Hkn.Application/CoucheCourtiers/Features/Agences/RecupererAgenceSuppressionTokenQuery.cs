using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Agences;
public class RecupererAgenceSuppressionTokenQuery : IRequest<Guid?>
{
    public required Guid Id { get; set; }

    public class Handler : IRequestHandler<RecupererAgenceSuppressionTokenQuery, Guid?>
    {
        private readonly ICourtierService _courtiersServices;

        public Handler(ICourtierService courtiersService)
        {
            _courtiersServices = courtiersService;
        }

        public async Task<Guid?> Handle(RecupererAgenceSuppressionTokenQuery request, CancellationToken cancellationToken)
        {
            Guid? token = await _courtiersServices
                .GetAgenceSuppressionTokenAsync(
                    request.Id,
                    cancellationToken);

            return token;
        }
    }
}