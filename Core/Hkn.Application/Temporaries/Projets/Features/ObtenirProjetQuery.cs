using Hkn.Application.Temporaries.Projets.Interfaces;
using Hkn.Application.Temporaries.Projets.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Hkn.Application.Temporaries.Projets.Features;

public class ObtenirProjetQuery : IRequest<Projet>
{
    public required Guid ProjetId { get; set; }

    private class Handler : IRequestHandler<ObtenirProjetQuery, Projet>
    {
        private readonly IProjetsService _projetsServices;

        public Handler(IProjetsService projetsServices)
        {
            _projetsServices = projetsServices;
        }

        public async Task<Projet> Handle(ObtenirProjetQuery request, CancellationToken cancellationToken)
        {
            Projet projet = await _projetsServices
                .GetProjetAsync(
                    request.ProjetId,
                    cancellationToken);

            return projet;
        }
    }
}
