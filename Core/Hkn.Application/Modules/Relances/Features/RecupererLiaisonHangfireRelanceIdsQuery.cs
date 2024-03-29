using Hkn.Application.Modules.Relances.Interfaces;
using Hkn.Application.Modules.Relances.Models;
using MediatR;

namespace Hkn.Application.Modules.Relances.Features;
public class RecupererLiaisonHangfireRelanceIdsQuery : IRequest<LiaisonHangfireRelance>
{
    public required string HangfireId { get; set; }
    public required Guid ModuleId { get; set; }

    public class Handler : IRequestHandler<RecupererLiaisonHangfireRelanceIdsQuery, LiaisonHangfireRelance>
    {
        private readonly ILiaisonsHangfireRelancesService _liaisonsHangfireRelancesServices;

        public Handler(ILiaisonsHangfireRelancesService liaisonsHangfireRelancesService)
        {
            _liaisonsHangfireRelancesServices = liaisonsHangfireRelancesService;
        }

        public async Task<LiaisonHangfireRelance> Handle(RecupererLiaisonHangfireRelanceIdsQuery request, CancellationToken cancellationToken)
        {
            LiaisonHangfireRelance liaison = await _liaisonsHangfireRelancesServices.GetLiaisonHangfireRelanceIdsAsync(request.HangfireId, request.ModuleId, cancellationToken);

            return liaison;
        }
    }
}
