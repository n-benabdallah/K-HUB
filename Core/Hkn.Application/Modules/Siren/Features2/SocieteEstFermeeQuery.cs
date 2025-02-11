using Hkn.Application.Modules.Siren.Interfaces;
using MediatR;

namespace Hkn.Application.Modules.Siren.Features;
public class SocieteEstFermeeQuery : IRequest<bool>
{
    public string Siren { get; set; }

    public SocieteEstFermeeQuery(string siren)
    {
        Siren = siren;
    }

    private class Handler : IRequestHandler<SocieteEstFermeeQuery, bool>
    {
        private readonly ISirenService _sirenService;

        public Handler(ISirenService sirenService)
        {
            _sirenService = sirenService;
        }

        public async Task<bool> Handle(SocieteEstFermeeQuery request, CancellationToken ct)
        {
            bool? fermee = await _sirenService.IsFermeeAsync(request.Siren);

            if (fermee == null)
            {
                throw new ArgumentNullException(nameof(fermee));
            }

            return (bool)fermee;
        }
    }
}