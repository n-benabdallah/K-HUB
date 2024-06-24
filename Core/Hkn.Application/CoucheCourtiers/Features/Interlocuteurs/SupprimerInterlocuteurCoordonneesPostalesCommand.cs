using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
public class SupprimerInterlocuteurCoordonneesPostalesCommand : IRequest<InterlocuteurCoordonneesPostales>
{
    public required Guid CoordoonneesPostalesId { get; set; }
    public Guid SuppressionToken { get; set; } = Guid.NewGuid();

    private class Handler : IRequestHandler<SupprimerInterlocuteurCoordonneesPostalesCommand, InterlocuteurCoordonneesPostales>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<InterlocuteurCoordonneesPostales> Handle(SupprimerInterlocuteurCoordonneesPostalesCommand request, CancellationToken cancellationToken)
        {
            InterlocuteurCoordonneesPostales coordonnees = await _courtiersServices
                .SoftDeleteInterlocuteurCoordonneesPostalesAsync(
                    request.CoordoonneesPostalesId,
                    request.SuppressionToken,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return coordonnees;
        }
    }
}