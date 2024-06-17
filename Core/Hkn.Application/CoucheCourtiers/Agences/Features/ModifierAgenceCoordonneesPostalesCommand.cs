using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class ModifierAgenceCoordonneesPostalesCommand : IRequest<AgenceCoordonneesPostales>
{
    public required AgenceCoordonneesPostales CoordonneesPostales { get; set; }

    private class Handler : IRequestHandler<ModifierAgenceCoordonneesPostalesCommand, AgenceCoordonneesPostales>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<AgenceCoordonneesPostales> Handle(ModifierAgenceCoordonneesPostalesCommand request, CancellationToken cancellationToken)
        {
            AgenceCoordonneesPostales coordonneesPostales = await _courtiersServices
                 .GetAgenceCoordonneesPostalesByIdAsync(
                     request.CoordonneesPostales.Id,
                     cancellationToken
                 );

            if (coordonneesPostales.Type != request.CoordonneesPostales.Type)
            {
                throw new ArgumentException("On ne peut pas modifier le type des coordonnées postales");
            }

            AgenceCoordonneesPostales coordonnees = await _courtiersServices
                .UpdateAgenceCoordonneesPostalesAsync(
                    request.CoordonneesPostales,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return coordonnees;
        }
    }
}