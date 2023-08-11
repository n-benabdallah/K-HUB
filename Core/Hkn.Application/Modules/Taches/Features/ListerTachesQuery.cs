using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Application.Modules.Taches.Features;

public class ListerTachesQuery : IRequest<IEnumerable<Tache>>
{
    private class Handler : IRequestHandler<ListerTachesQuery, IEnumerable<Tache>>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITachesService _tachesService;

        public Handler(IHttpContextAccessor httpContextAccessor, ITachesService tachesService)
        {
            _httpContextAccessor = httpContextAccessor;
            _tachesService = tachesService;
        }

        public async Task<IEnumerable<Tache>> Handle(ListerTachesQuery request, CancellationToken cancellationToken)
        {
            IEnumerable<Tache> taches = await _tachesService
                .GetTachesAsync(cancellationToken);

            return taches;
        }
    }
}
