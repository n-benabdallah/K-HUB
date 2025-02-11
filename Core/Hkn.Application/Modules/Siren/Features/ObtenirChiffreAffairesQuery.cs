using Hkn.Application.Modules.Siren.Interfaces;
using Hkn.Application.Modules.Siren.Models;
using MediatR;

namespace Hkn.Application.Modules.Siren.Features;
public class ObtenirChiffreAffairesQuery : IRequest<FinanceParAnnee>
{
    public string Siren { get; set; }
    public string Annee { get; set; }

    public ObtenirChiffreAffairesQuery(string siren, string annee)
    {
        Siren = siren;
        Annee = annee;
    }

    private class Handler : IRequestHandler<ObtenirChiffreAffairesQuery, FinanceParAnnee>
    {
        private readonly ISirenService _sirenService;

        public Handler(ISirenService sirenService)
        {
            _sirenService = sirenService;
        }

        public async Task<FinanceParAnnee> Handle(ObtenirChiffreAffairesQuery request, CancellationToken ct)
        {
            List<FinanceParAnnee>? finances = await _sirenService.GetFinancesAsync(request.Siren);

            if (finances == null)
            {
                throw new ArgumentNullException(nameof(finances));
            }

            int? annee;
            if (request.Annee == "dernier")
            {
                annee = finances.Max(e => e.Annee);
            } 
            else
            {
                bool parsed = int.TryParse(request.Annee, out int res);
                if (!parsed)
                    throw new ArgumentException("L'année donnée n'est pas valable");

                annee = res;
            }

            FinanceParAnnee dernierCA = finances.First(s => s.Annee == annee);

            return dernierCA;
        }
    }
}