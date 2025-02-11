using Hkn.Application.Modules.Siren.Interfaces;
using Hkn.Application.Modules.Siren.Models;
using MediatR;

namespace Hkn.Application.Modules.Siren.Features;
public class ObtenirEffectifQuery : IRequest<EffectifSalarie>
{
    public string Siren { get; set; }

    public ObtenirEffectifQuery(string siren)
    {
        Siren = siren;
    }

    private class Handler : IRequestHandler<ObtenirEffectifQuery, EffectifSalarie>
    {
        private readonly ISirenService _sirenService;

        public Handler(ISirenService sirenService)
        {
            _sirenService = sirenService;
        }

        public async Task<EffectifSalarie> Handle(ObtenirEffectifQuery request, CancellationToken ct)
        {
            EffectifSalarie? effectif = await _sirenService.GetEffectifAsync(request.Siren);

            if (effectif == null)
            {
                throw new ArgumentNullException(nameof(effectif));
            }

            return effectif;
        }
    }
}