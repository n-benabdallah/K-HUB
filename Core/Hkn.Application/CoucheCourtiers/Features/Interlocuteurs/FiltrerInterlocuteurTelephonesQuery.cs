using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
public class FiltrerInterlocuteurTelephonesQuery : IRequest<List<InterlocuteurTelephone>>
{
    public required InterlocuteurTelephoneFiltre Filtre { get; set; }

    public class Handler : IRequestHandler<FiltrerInterlocuteurTelephonesQuery, List<InterlocuteurTelephone>>
    {
        private readonly ICourtierService _courtiersServices;

        public Handler(ICourtierService courtierService)
        {
            _courtiersServices = courtierService;
        }

        public async Task<List<InterlocuteurTelephone>> Handle(FiltrerInterlocuteurTelephonesQuery request, CancellationToken cancellationToken)
        {
            InterlocuteurTelephoneFiltre dto = request.Filtre;

            List<InterlocuteurTelephone> liste = await _courtiersServices
                .FilterInterlocuteurTelephonesAsync(
                    dto,
                    cancellationToken);

            return liste;
        }
    }
}