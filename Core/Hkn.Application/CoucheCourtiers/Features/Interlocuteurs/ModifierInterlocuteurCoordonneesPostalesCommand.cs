using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Enums;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
public class ModifierInterlocuteurCoordonneesPostalesCommand : IRequest<InterlocuteurCoordonneesPostales>
{
    public required InterlocuteurCoordonneesPostales CoordonneesPostales { get; set; }

    private class Handler : IRequestHandler<ModifierInterlocuteurCoordonneesPostalesCommand, InterlocuteurCoordonneesPostales>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<InterlocuteurCoordonneesPostales> Handle(ModifierInterlocuteurCoordonneesPostalesCommand request, CancellationToken cancellationToken)
        {
            InterlocuteurCoordonneesPostales coordonneesPostales = await _courtiersServices
                 .GetInterlocuteurCoordonneesPostalesByIdAsync(
                     request.CoordonneesPostales.Id,
                     cancellationToken
                 );

            if (coordonneesPostales.Interlocuteur != null && coordonneesPostales.Interlocuteur.EstSupprime)
            {
                throw new ArgumentException("L'interlocuteur a été supprimé");
            }

            if (coordonneesPostales.Interlocuteur != null && coordonneesPostales.Interlocuteur.Statut == InterlocuteurStatut.Inactif)
            {
                throw new ArgumentException("L'interlocuteur a été désactivé");
            }

            if (coordonneesPostales.Type != request.CoordonneesPostales.Type)
            {
                throw new ArgumentException("On ne peut pas modifier le type des coordonnées postales");
            }

            InterlocuteurCoordonneesPostales coordonnees = await _courtiersServices
                .UpdateInterlocuteurCoordonneesPostalesAsync(
                    request.CoordonneesPostales,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return coordonnees;
        }
    }
}