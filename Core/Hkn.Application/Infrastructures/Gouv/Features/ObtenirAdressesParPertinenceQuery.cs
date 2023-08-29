using Hkn.Application.Common.Interfaces;
using Hkn.Application.Common.Models.Adresses;
using MediatR;

namespace Hkn.Application.Infrastructures.Gouv.Features;

public class ObtenirAdressesParPertinenceQuery : IRequest<IEnumerable<Adresse>>
{
    public required string Recherche { get; set; }

    private class Handler : IRequestHandler<ObtenirAdressesParPertinenceQuery, IEnumerable<Adresse>>
    {
        private readonly IAdresseService _adresseService;

        public Handler(IAdresseService adresseService)
        {
            _adresseService = adresseService;
        }

        public async Task<IEnumerable<Adresse>> Handle(
            ObtenirAdressesParPertinenceQuery request,
            CancellationToken cancellationToken)
        {
            var results = await _adresseService
                .GetAddressesAsync(request.Recherche, limit: 10);

            return results;
        }
    }
}
