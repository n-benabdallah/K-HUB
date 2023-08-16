using Hkn.Application.Common;
using Hkn.Application.Modules.Procedures.Interfaces;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Application.Temporaries.Users.Interfaces;
using MediatR;

namespace Hkn.Application.Modules.Taches.Features;


public class SupprimerProcedureCommand : IRequest<Procedure>
{
    public required Guid ProcedureId { get; set; }

    private class Handler : IRequestHandler<SupprimerProcedureCommand, Procedure>
    {
        private readonly IProceduresService _proceduresService;
        private readonly IHokenDbContext _context;

        public Handler(
            IProceduresService proceduresService,
            IHokenDbContext context)
        {
            _proceduresService = proceduresService;
            _context = context;
        }

        public async Task<Procedure> Handle(
            SupprimerProcedureCommand request,
            CancellationToken cancellationToken)
        {
            Procedure procedure = await _proceduresService.DeleteProcedureAsync(
                request.ProcedureId, 
                cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return procedure;
        }
    }
}