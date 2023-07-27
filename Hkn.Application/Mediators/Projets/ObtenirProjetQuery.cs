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
    public class ObtenirProjetQuery : IRequest<Projet>
    {
        public required ClaimsPrincipal Principal { get; set; }

        public required Guid ProjetId { get; set; }

        private class Handler : IRequestHandler<ObtenirProjetQuery, Projet>
        {
            private readonly IProjetsServices _projetsServices;

            public Handler(IProjetsServices projetsServices)
            {
                _projetsServices = projetsServices;
            }

            public async Task<Projet> Handle(ObtenirProjetQuery request, CancellationToken cancellationToken)
            {
                Projet projet = await _projetsServices
                    .GetProjetAsync(request.Principal, request.ProjetId, cancellationToken);

                return projet;
            }
        }
    }
}
