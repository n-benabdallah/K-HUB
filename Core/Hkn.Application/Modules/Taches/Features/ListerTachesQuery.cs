using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Application.Temporaries.Projets.Interfaces;
using Hkn.Application.Temporaries.Projets.Models;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Hkn.Application.Modules.Taches.Features;

public class ListerTachesQuery : IRequest<IEnumerable<Tache>>
{
    private class Handler : IRequestHandler<ListerTachesQuery, IEnumerable<Tache>>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITachesService _tachesService;
        private readonly IProjetsService _projetsService;

        public Handler(
            IHttpContextAccessor httpContextAccessor,
            ITachesService tachesService,
            IProjetsService projetsService)
        {
            _httpContextAccessor = httpContextAccessor;
            _tachesService = tachesService;
            _projetsService = projetsService;
        }

        public async Task<IEnumerable<Tache>> Handle(ListerTachesQuery request, CancellationToken cancellationToken)
        {
            var today = new DateOnly(
                DateTime.Today.Year, 
                DateTime.Today.Month, 
                DateTime.Today.Day);

            IEnumerable<Tache> taches = await _tachesService
                .GetTachesByDateAsync(today, cancellationToken);

            return taches;
        }
    }
}
