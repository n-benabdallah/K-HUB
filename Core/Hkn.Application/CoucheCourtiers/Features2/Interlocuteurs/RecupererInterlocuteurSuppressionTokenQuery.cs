using Hkn.Application.CoucheCourtiers.Features.Agences;
using Hkn.Application.CoucheCourtiers.Interfaces;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
public class RecupererInterlocuteurSuppressionTokenQuery : IRequest<Guid?>
{
    public required Guid Id { get; set; }

    public class Handler : IRequestHandler<RecupererInterlocuteurSuppressionTokenQuery, Guid?>
    {
        private readonly ICourtierService _courtiersServices;

        public Handler(ICourtierService courtiersService)
        {
            _courtiersServices = courtiersService;
        }

        public async Task<Guid?> Handle(RecupererInterlocuteurSuppressionTokenQuery request, CancellationToken cancellationToken)
        {
            Guid? token = await _courtiersServices
                .GetInterlocuteurSuppressionTokenAsync(
                    request.Id,
                    cancellationToken);

            return token;
        }
    }
}