using Hkn.Application.Modules.Relances.Interfaces;
using Hkn.Application.Modules.Relances.Models;
using MediatR;

namespace Hkn.Application.Modules.Relances.Features;
public class RecupererLienHangfireRelanceIdsQuery : IRequest<LienHangfireRelance>
{
    public required string HangfireId { get; set; }
    public required Guid ModuleId { get; set; }

    public class Handler : IRequestHandler<RecupererLienHangfireRelanceIdsQuery, LienHangfireRelance>
    {
        private readonly ILiensHangfireRelancesService _liensHangfireRelancesServices;

        public Handler(ILiensHangfireRelancesService liensHangfireRelancesService)
        {
            _liensHangfireRelancesServices = liensHangfireRelancesService;
        }

        public async Task<LienHangfireRelance> Handle(RecupererLienHangfireRelanceIdsQuery request, CancellationToken cancellationToken)
        {
            LienHangfireRelance lien = await _liensHangfireRelancesServices.GetLienHangfireRelanceIdsAsync(request.HangfireId, request.ModuleId, cancellationToken);

            return lien;
        }
    }
}
