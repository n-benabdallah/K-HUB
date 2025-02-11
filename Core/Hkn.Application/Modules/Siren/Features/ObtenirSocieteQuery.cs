using Hkn.Application.Modules.Siren.Interfaces;
using Hkn.Application.Modules.Siren.Models;
using MediatR;

namespace Hkn.Application.Modules.Siren.Features;
public class ObtenirSocieteQuery : IRequest<Societe>
{
    public string Siren { get; set; }

    public ObtenirSocieteQuery(string siren)
    {
        Siren = siren;
    }

    private class Handler : IRequestHandler<ObtenirSocieteQuery, Societe>
    {
        private readonly ISirenService _sirenService;

        public Handler(ISirenService sirenService)
        {
            _sirenService = sirenService;
        }

        public async Task<Societe> Handle(ObtenirSocieteQuery request, CancellationToken ct)
        {
            Societe? societe = await _sirenService.GetSocieteAsync(request.Siren);

            if (societe == null)
            {
                throw new ArgumentNullException(nameof(societe));
            }

            return societe;
        }
    }
}
