using Hkn.Application.Modules.Siren.Interfaces;
using MediatR;

namespace Hkn.Application.Modules.Siren.Features;
public class EntrepriseFermeeQuery : IRequest<bool>
{
    public string Siren { get; set; }

    public EntrepriseFermeeQuery(string siren)
    {
        Siren = siren;
    }

    private class Handler : IRequestHandler<EntrepriseFermeeQuery, bool>
    {
        private readonly ISirenService _sirenService;

        public Handler(ISirenService sirenService)
        {
            _sirenService = sirenService;
        }

        public async Task<bool> Handle(EntrepriseFermeeQuery request, CancellationToken ct)
        {
            bool? fermee = await _sirenService.GetFermeeAsync(request.Siren);

            if (fermee == null)
            {
                throw new ArgumentNullException(nameof(fermee));
            }

            return (bool)fermee;
        }
    }
}