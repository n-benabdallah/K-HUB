using Hkn.Application.Modules.Procedures.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using MediatR;

namespace Hkn.Application.Modules.Taches.Features;

public class ObtenirProcedureQuery : IRequest<Procedure>
{
    public required Guid ProcedureId { get; set; }

    private class Handler : IRequestHandler<ObtenirProcedureQuery, Procedure>
    {
        private readonly IProceduresService _proceduresService;

        public Handler(IProceduresService proceduresService)
        {
            _proceduresService = proceduresService;
        }

        public async Task<Procedure> Handle(
            ObtenirProcedureQuery request,
            CancellationToken cancellationToken)
        {
            Procedure procedure = await _proceduresService
                .GetProcedureAsync(request.ProcedureId, cancellationToken);

            return procedure;
        }
    }
}
