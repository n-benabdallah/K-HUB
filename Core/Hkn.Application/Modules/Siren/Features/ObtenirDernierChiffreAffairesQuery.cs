using Hkn.Application.Modules.Siren.Interfaces;
using Hkn.Application.Modules.Siren.Models;
using MediatR;

namespace Hkn.Application.Modules.Siren.Features;
public class ObtenirDernierChiffreAffairesQuery : IRequest<FinanceParAnnee>
{
    public string Siren { get; set; }

    public ObtenirDernierChiffreAffairesQuery(string siren)
    {
        Siren = siren;
    }

    private class Handler : IRequestHandler<ObtenirDernierChiffreAffairesQuery, FinanceParAnnee>
    {
        private readonly ISirenService _sirenService;

        public Handler(ISirenService sirenService)
        {
            _sirenService = sirenService;
        }

        public async Task<FinanceParAnnee> Handle(ObtenirDernierChiffreAffairesQuery request, CancellationToken ct)
        {
            List<FinanceParAnnee>? finances = await _sirenService.GetFinancesAsync(request.Siren);

            if (finances == null)
            {
                throw new ArgumentNullException(nameof(finances));
            }

            int? derniereAnnee = finances.Max(e => e.Annee);

            FinanceParAnnee dernierCA = finances.First(s => s.Annee == derniereAnnee);

            return dernierCA;
        }
    }
}