using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Procedures.Interfaces;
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

public class ListerProceduresQuery : IRequest<IEnumerable<Procedure>>
{
    private class Handler : IRequestHandler<ListerProceduresQuery, IEnumerable<Procedure>>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IProceduresService _proceduresService;

        public Handler(
            IHttpContextAccessor httpContextAccessor, 
            IProceduresService proceduresService)
        {
            _httpContextAccessor = httpContextAccessor;
            _proceduresService = proceduresService;
        }

        public async Task<IEnumerable<Procedure>> Handle(
            ListerProceduresQuery request, 
            CancellationToken cancellationToken)
        {
            IEnumerable<Procedure> taches = await _proceduresService
                .GetProceduresAsync(cancellationToken);

            return taches;
        }
    }
}
