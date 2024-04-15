using Hkn.Application.Modules.Siren.Interfaces;
using Hkn.Application.Modules.Siren.Models;
using MediatR;

namespace Hkn.Application.Modules.Siren.Features;
public class ObtenirInfosSocieteQuery : IRequest<Societe>
{
    public string Siren { get; set; }

    public ObtenirInfosSocieteQuery(string siren)
    {
        Siren = siren;
    }

    private class Handler : IRequestHandler<ObtenirInfosSocieteQuery, Societe>
    {
        private readonly ISirenService _sirenService;

        public Handler(ISirenService sirenService)
        {
            _sirenService = sirenService;
        }

        public async Task<Societe> Handle(ObtenirInfosSocieteQuery request, CancellationToken ct)
        {
            Societe? societe = await _sirenService.GetInfosSocieteAsync(request.Siren);

            if (societe == null)
            {
                throw new ArgumentNullException(nameof(societe));
            }

            return societe;
        }
    }
}
