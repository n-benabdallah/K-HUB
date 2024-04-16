using Hkn.Application.Modules.Siren.Interfaces;
using MediatR;

namespace Hkn.Application.Modules.Siren.Features;
public class ObtenirEffectifQuery : IRequest<string>
{
    public string Siren { get; set; }

    public ObtenirEffectifQuery(string siren)
    {
        Siren = siren;
    }

    private class Handler : IRequestHandler<ObtenirEffectifQuery, string>
    {
        private readonly ISirenService _sirenService;

        public Handler(ISirenService sirenService)
        {
            _sirenService = sirenService;
        }

        public async Task<string> Handle(ObtenirEffectifQuery request, CancellationToken ct)
        {
            string? effectif = await _sirenService.GetEffectifAsync(request.Siren);

            if (effectif == null)
            {
                throw new ArgumentNullException(nameof(effectif));
            }

            return effectif;
        }
    }
}