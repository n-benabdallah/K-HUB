using Hkn.Application.Modules.Siren.Interfaces;
using MediatR;

namespace Hkn.Application.Modules.Siren.Features;
public class ObtenirDernierChiffreAffairesQuery : IRequest<long>
{
    public string Siren { get; set; }

    public ObtenirDernierChiffreAffairesQuery(string siren)
    {
        Siren = siren;
    }

    private class Handler : IRequestHandler<ObtenirDernierChiffreAffairesQuery, long>
    {
        private readonly ISirenService _sirenService;

        public Handler(ISirenService sirenService)
        {
            _sirenService = sirenService;
        }

        public async Task<long> Handle(ObtenirDernierChiffreAffairesQuery request, CancellationToken ct)
        {
            long? chiffreAffaires = await _sirenService.GetDernierChiffreAffairesAsync(request.Siren);

            if (chiffreAffaires == null)
            {
                throw new ArgumentNullException(nameof(chiffreAffaires));
            }

            return (long)chiffreAffaires;
        }
    }
}