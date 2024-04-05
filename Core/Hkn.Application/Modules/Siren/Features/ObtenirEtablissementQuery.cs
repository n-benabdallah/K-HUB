using Hkn.Application.Modules.Siren.Interfaces;
using Hkn.Application.Modules.Siren.Models;
using MediatR;

namespace Hkn.Application.Modules.Siren.Features;
public class ObtenirEtablissementQuery : IRequest<Etablissement>
{
    public string Siren { get; set; }

    public ObtenirEtablissementQuery(string siren)
    {
        Siren = siren;
    }

    private class Handler : IRequestHandler<ObtenirEtablissementQuery, Etablissement>
    {
        private readonly ISirenService _sirenService;

        public Handler(ISirenService sirenService)
        {
            _sirenService = sirenService;
        }

        public async Task<Etablissement> Handle(ObtenirEtablissementQuery request, CancellationToken ct)
        {
            Etablissement? etablissement =  await _sirenService.GetEtablissementAsync(request.Siren);

            if (etablissement == null)
            {
                throw new ArgumentNullException(nameof(etablissement));
            }

            return etablissement;
        }
    }
}
