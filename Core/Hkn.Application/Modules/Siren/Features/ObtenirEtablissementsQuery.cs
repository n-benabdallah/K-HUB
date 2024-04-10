using Hkn.Application.Modules.Siren.Interfaces;
using Hkn.Application.Modules.Siren.Models;
using Hkn.Infrastructure.Data.Siren.Models;
using MediatR;

namespace Hkn.Application.Modules.Siren.Features;
public class ObtenirEtablissementsQuery : IRequest<List<Etablissement>>
{
    public string Siren { get; set; }

    public ObtenirEtablissementsQuery(string siren)
    {
        Siren = siren;
    }

    private class Handler : IRequestHandler<ObtenirEtablissementsQuery, List<Etablissement>>
    {
        private readonly ISirenService _sirenService;

        public Handler(ISirenService sirenService)
        {
            _sirenService = sirenService;
        }

        public async Task<List<Etablissement>> Handle(ObtenirEtablissementsQuery request, CancellationToken ct)
        {
            List<Etablissement>? etablissements = await _sirenService.GetEtablissementsAsync(request.Siren);

            if (etablissements == null)
            {
                throw new ArgumentNullException(nameof(etablissements));
            }

            return etablissements;
        }
    }
}