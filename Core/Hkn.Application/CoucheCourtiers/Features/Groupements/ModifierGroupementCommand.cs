using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Groupements;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Groupements;
public class ModifierGroupementCommand : IRequest<Groupement>
{
    public required Groupement Groupement { get; set; }

    private class Handler : IRequestHandler<ModifierGroupementCommand, Groupement>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<Groupement> Handle(ModifierGroupementCommand request, CancellationToken cancellationToken)
        {
            Groupement groupementDto = request.Groupement;

            _ = await _courtiersServices
                 .GetGroupementByIdAsync(
                     request.Groupement.Id,
                     cancellationToken
                 );

            Groupement groupementRes = await _courtiersServices
                .UpdateGroupementAsync(
                    groupementDto,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return groupementRes;
        }
    }
}