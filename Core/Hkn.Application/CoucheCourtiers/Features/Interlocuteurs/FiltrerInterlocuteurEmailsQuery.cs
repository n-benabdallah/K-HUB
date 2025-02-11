using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
public class FiltrerInterlocuteurEmailsQuery : IRequest<List<InterlocuteurEmail>>
{
    public required InterlocuteurEmailFiltre Filtre { get; set; }

    public class Handler : IRequestHandler<FiltrerInterlocuteurEmailsQuery, List<InterlocuteurEmail>>
    {
        private readonly ICourtierService _courtiersServices;

        public Handler(ICourtierService courtierService)
        {
            _courtiersServices = courtierService;
        }

        public async Task<List<InterlocuteurEmail>> Handle(FiltrerInterlocuteurEmailsQuery request, CancellationToken cancellationToken)
        {
            InterlocuteurEmailFiltre? dto = request.Filtre;

            List<InterlocuteurEmail> liste = await _courtiersServices
                .FilterInterlocuteurEmailsAsync(
                    dto,
                    cancellationToken);

            return liste;
        }
    }
}