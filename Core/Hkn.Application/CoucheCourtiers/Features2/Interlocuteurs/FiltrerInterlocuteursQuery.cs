using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
public class FiltrerInterlocuteursQuery : IRequest<List<Interlocuteur>>
{
    public required InterlocuteurFiltre Filtre { get; set; }

    public class Handler : IRequestHandler<FiltrerInterlocuteursQuery, List<Interlocuteur>>
    {
        private readonly ICourtierService _courtiersServices;

        public Handler(ICourtierService courtierService)
        {
            _courtiersServices = courtierService;
        }

        public async Task<List<Interlocuteur>> Handle(FiltrerInterlocuteursQuery request, CancellationToken cancellationToken)
        {
            InterlocuteurFiltre? dto = request.Filtre;

            List<Interlocuteur> liste = await _courtiersServices
                .FilterInterlocuteursAsync(
                    dto,
                    cancellationToken);

            return liste;
        }
    }
}
