using Hkn.Module.Notes.Models;
using Hkn.Module.Notes.Services;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Application.Mediators
{
    public class ObtenirProjetsQuery : IRequest<IEnumerable<Projet>>
    {
        public required ClaimsPrincipal Principal { get; set; }

        private class Handler : IRequestHandler<ObtenirProjetsQuery, IEnumerable<Projet>>
        {
            private readonly IProjetsServices _projetsServices;

            public Handler(IProjetsServices projetsServices)
            {
                _projetsServices = projetsServices;
            }

            public async Task<IEnumerable<Projet>> Handle(ObtenirProjetsQuery request, CancellationToken cancellationToken)
            {
                IEnumerable<Projet> projet = await _projetsServices
                    .GetProjetsAsync(request.Principal, cancellationToken);

                return projet;
            }
        }
    }
}
