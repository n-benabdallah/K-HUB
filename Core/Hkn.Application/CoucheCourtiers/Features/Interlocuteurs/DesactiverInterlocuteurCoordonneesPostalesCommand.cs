using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
public class DesactiverInterlocuteurCoordonneesPostalesCommand : IRequest<InterlocuteurCoordonneesPostales>
{
    public required Guid CoordonneesPostalesId { get; set; }

    private class Handler : IRequestHandler<DesactiverInterlocuteurCoordonneesPostalesCommand, InterlocuteurCoordonneesPostales>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<InterlocuteurCoordonneesPostales> Handle(DesactiverInterlocuteurCoordonneesPostalesCommand request, CancellationToken cancellationToken)
        {
            InterlocuteurCoordonneesPostales coordonnees = await _courtiersServices
                .DeactivateInterlocuteurCoordonneesPostalesAsync(
                    request.CoordonneesPostalesId,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return coordonnees;
        }
    }
}