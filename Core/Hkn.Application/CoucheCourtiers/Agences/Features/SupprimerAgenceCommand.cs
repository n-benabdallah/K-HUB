using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class SupprimerAgenceCommand : IRequest<Agence>
{
    public required Guid Id { get; set; }

    private class Handler : IRequestHandler<SupprimerAgenceCommand, Agence>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<Agence> Handle(SupprimerAgenceCommand request, CancellationToken cancellationToken)
        {
            Agence agenceDto = await _courtiersServices
                 .GetAgenceIdAsync(
                     request.Id,
                     cancellationToken
                 );

            if (agenceDto.CoordonneesBancaires != null)
            {
                foreach (AgenceCoordonneesBancaires coordonnee in agenceDto.CoordonneesBancaires)
                {
                    _ = await _courtiersServices
                        .DeleteCoordonneesBancairesAsync(
                            coordonnee,
                            cancellationToken);
                }
            }

            if (agenceDto.CoordonneesPostales != null)
            {
                foreach (AgenceCoordonneesPostales coordonnee in agenceDto.CoordonneesPostales)
                {
                    _ = await _courtiersServices
                        .DeleteCoordonneesPostalesAsync(
                            coordonnee,
                            cancellationToken);
                }
            }

            if (agenceDto.Emails != null)
            {
                foreach (AgenceEmail email in agenceDto.Emails)
                {
                    _ = await _courtiersServices
                        .DeleteEmailAsync(
                            email,
                            cancellationToken);
                }
            }

            if (agenceDto.Telephones != null)
            {
                foreach (AgenceTelephone telephone in agenceDto.Telephones)
                {
                    _ = await _courtiersServices
                        .DeleteTelephoneAsync(
                            telephone,
                            cancellationToken);
                }
            }

            Agence agence = await _courtiersServices
                .DeleteAgenceAsync(
                    agenceDto,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return agence;
        }
    }
}