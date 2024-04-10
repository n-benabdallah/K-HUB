using Hkn.Application.Modules.Siren.Interfaces;
using Hkn.Application.Modules.Siren.Models;
using MediatR;

namespace Hkn.Application.Modules.Siren.Features;
public class ObtenirInfosSociete : IRequest<Societe>
{
    public string Siren { get; set; }

    public ObtenirInfosSociete(string siren)
    {
        Siren = siren;
    }

    private class Handler : IRequestHandler<ObtenirInfosSociete, Societe>
    {
        private readonly ISirenService _sirenService;

        public Handler(ISirenService sirenService)
        {
            _sirenService = sirenService;
        }

        public async Task<Societe> Handle(ObtenirInfosSociete request, CancellationToken ct)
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
