using Hkn.Application.Modules.Siren.Interfaces;
using Hkn.Application.Modules.Siren.Models;
using MediatR;

namespace Hkn.Application.Modules.Siren.Features;
public class ObtenirCoordonneesPostalesQuery : IRequest<CoordonneesPostales>
{
    public string Siren { get; set; }

    public ObtenirCoordonneesPostalesQuery(string siren)
    {
        Siren = siren;
    }

    private class Handler : IRequestHandler<ObtenirCoordonneesPostalesQuery, CoordonneesPostales>
    {
        private readonly ISirenService _sirenService;

        public Handler(ISirenService sirenService)
        {
            _sirenService = sirenService;
        }

        public async Task<CoordonneesPostales> Handle(ObtenirCoordonneesPostalesQuery request, CancellationToken ct)
        {
            CoordonneesPostales? coordonnees = await _sirenService.GetCoordonneesPostalesAsync(request.Siren);

            if (coordonnees == null)
            {
                throw new ArgumentNullException(nameof(coordonnees));
            }

            return coordonnees;
        }
    }
}