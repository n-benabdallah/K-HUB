using Hkn.Application.Modules.Relances.Models;
using MediatR;

namespace Hkn.Application.Modules.Relances.Features;
public class FiltrerRelancesQuery : IRequest<List<Relance>>
{
    public required RelanceFiltre Filtre { get; set; }

    public class Handler : IRequestHandler<FiltrerRelancesQuery, List<Relance>>
    {
        private readonly IRelancesService _relancesServices;

        public Handler(IRelancesService relancesService)
        {
            _relancesServices = relancesService;
        }

        public async Task<List<Relance>> Handle(FiltrerRelancesQuery request, CancellationToken cancellationToken)
        {
            RelanceFiltre dto = request.Filtre;

            List<Relance> liste = await _relancesServices
                .FilterRelancesAsync(
                    dto,
                    cancellationToken);

            return liste;
        }
    }
}
