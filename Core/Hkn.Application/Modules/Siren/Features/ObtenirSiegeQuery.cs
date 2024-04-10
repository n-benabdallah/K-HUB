using Hkn.Application.Modules.Siren.Interfaces;
using Hkn.Application.Modules.Siren.Models;
using Hkn.Infrastructure.Data.Siren.Models;
using MediatR;

namespace Hkn.Application.Modules.Siren.Features;
public class ObtenirSiegeQuery : IRequest<Siege>
{
    public string Siren { get; set; }

    public ObtenirSiegeQuery(string siren)
    {
        Siren = siren;
    }

    private class Handler : IRequestHandler<ObtenirSiegeQuery, Siege>
    {
        private readonly ISirenService _sirenService;

        public Handler(ISirenService sirenService)
        {
            _sirenService = sirenService;
        }

        public async Task<Siege> Handle(ObtenirSiegeQuery request, CancellationToken ct)
        {
            Siege? siege =  await _sirenService.GetSiegeAsync(request.Siren);

            if (siege == null)
            {
                throw new ArgumentNullException(nameof(siege));
            }

            return siege;
        }
    }
}
