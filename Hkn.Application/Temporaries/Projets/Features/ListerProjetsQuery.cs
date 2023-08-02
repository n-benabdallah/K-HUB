using Hkn.Application.Common.Abstractions;
using Hkn.Application.Temporaries.Projets.Interfaces;
using Hkn.Application.Temporaries.Projets.Models;
using MediatR;
using System.Security.Claims;

namespace Hkn.Application.Temporaries.Projets.Features;

public class ListerProjetsQuery : IRequest<IEnumerable<Projet>>, IClaimsPrincipal
{
    public required ClaimsPrincipal Principal { get; set; }

    private class Handler : IRequestHandler<ListerProjetsQuery, IEnumerable<Projet>>
    {
        private readonly IProjetsService _projetsServices;

        public Handler(IProjetsService projetsServices)
        {
            _projetsServices = projetsServices;
        }

        public async Task<IEnumerable<Projet>> Handle(ListerProjetsQuery request, CancellationToken cancellationToken)
        {
            IEnumerable<Projet> projet = await _projetsServices
                .GetProjetsAsync(
                    request.Principal,
                    cancellationToken);

            return projet;
        }
    }
}
