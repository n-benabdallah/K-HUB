using Hkn.Application.Common;
using Hkn.Application.Modules.Procedures.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Application.Temporaries.Users.Interfaces;
using MediatR;

namespace Hkn.Application.Modules.Taches.Features;


public class ModifierProcedureCommand : IRequest<Procedure>
{
    public required Procedure Procedure { get; set; }

    private class Handler : IRequestHandler<ModifierProcedureCommand, Procedure>
    {
        private readonly IProceduresService _proceduresService;
        private readonly IUsersService _usersService;
        private readonly IHokenDbContext _context;

        public Handler(
            IProceduresService proceduresService,
            IUsersService usersService,
            IHokenDbContext context)
        {
            _proceduresService = proceduresService;
            _usersService = usersService;
            _context = context;
        }

        public async Task<Procedure> Handle(
            ModifierProcedureCommand request,
            CancellationToken cancellationToken)
        {
            Procedure procedure = await _proceduresService.UpdateProcedureAsync(
                request.Procedure,
                cancellationToken);
            _ = await _context.SaveChangesAsync(cancellationToken);

            return procedure;
        }
    }
}
