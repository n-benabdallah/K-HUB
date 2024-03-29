using AutoMapper;
using Hkn.Application.Modules.Relances.Interfaces;
using Hkn.Application.Modules.Relances.Models;
using MediatR;

namespace Hkn.Application.Modules.Relances.Features;
public class FiltrerLiensHangfireRelancesQuery : IRequest<List<LienHangfireRelance>>
{
    public string? HangfireId { get; set; }
    public Guid? ModuleId { get; set; }

    public class Handler : IRequestHandler<FiltrerLiensHangfireRelancesQuery, List<LienHangfireRelance>>
    {
        private readonly ILiensHangfireRelancesService _liensHangfireRelancesService;

        public Handler(ILiensHangfireRelancesService liensHangfireRelancesService)
        {
            _liensHangfireRelancesService = liensHangfireRelancesService;
        }

        public async Task<List<LienHangfireRelance>> Handle(FiltrerLiensHangfireRelancesQuery request, CancellationToken cancellationToken)
        {
            List<LienHangfireRelance> liste = await _liensHangfireRelancesService
                .FilterLiensHangfireRelancesAsync(
                    request.HangfireId,
                    request.ModuleId);

            return liste;
        }
    }
}