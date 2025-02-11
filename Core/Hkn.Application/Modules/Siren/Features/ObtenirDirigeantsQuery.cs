using Hkn.Application.Modules.Siren.Interfaces;
using Hkn.Application.Modules.Siren.Models;
using MediatR;

namespace Hkn.Application.Modules.Siren.Features;
public class ObtenirDirigeantsQuery : IRequest<List<Dirigeant>>
{
    public string Siren { get; set; }

    public ObtenirDirigeantsQuery(string siren)
    {
        Siren = siren;
    }

    private class Handler : IRequestHandler<ObtenirDirigeantsQuery, List<Dirigeant>>
    {
        private readonly ISirenService _sirenService;

        public Handler(ISirenService sirenService)
        {
            _sirenService = sirenService;
        }

        public async Task<List<Dirigeant>> Handle(ObtenirDirigeantsQuery request, CancellationToken ct)
        {
            List<Dirigeant>? dirigeants = await _sirenService.GetDirigeantsAsync(request.Siren);

            if (dirigeants == null)
            {
                throw new ArgumentNullException(nameof(dirigeants));
            }

            return dirigeants;
        }
    }
}