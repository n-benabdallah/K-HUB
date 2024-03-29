using AutoMapper;
using Hkn.Application.Modules.Relances.Interfaces;
using Hkn.Application.Modules.Relances.Models;
using MediatR;

namespace Hkn.Application.Modules.Relances.Features;
public class FiltrerLiaisonsHangfireRelancesQuery : IRequest<List<LiaisonHangfireRelance>>
{
    public string? HangfireId { get; set; }
    public Guid? ModuleId { get; set; }

    public class Handler : IRequestHandler<FiltrerLiaisonsHangfireRelancesQuery, List<LiaisonHangfireRelance>>
    {
        private readonly ILiaisonsHangfireRelancesService _liaisonsHangfireRelancesService;

        public Handler(ILiaisonsHangfireRelancesService liaisonsHangfireRelancesService)
        {
            _liaisonsHangfireRelancesService = liaisonsHangfireRelancesService;
        }

        public async Task<List<LiaisonHangfireRelance>> Handle(FiltrerLiaisonsHangfireRelancesQuery request, CancellationToken cancellationToken)
        {
            List<LiaisonHangfireRelance> liste = await _liaisonsHangfireRelancesService
                .FilterLiaisonsHangfireRelancesAsync(
                    request.HangfireId,
                    request.ModuleId);

            return liste;
        }
    }
}