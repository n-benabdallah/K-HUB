using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Enums;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
public class ModifierInterlocuteurEmailCommand : IRequest<InterlocuteurEmail>
{
    public required InterlocuteurEmail Email { get; set; }

    private class Handler : IRequestHandler<ModifierInterlocuteurEmailCommand, InterlocuteurEmail>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<InterlocuteurEmail> Handle(ModifierInterlocuteurEmailCommand request, CancellationToken cancellationToken)
        {
            InterlocuteurEmail email = await _courtiersServices
                 .GetInterlocuteurEmailByIdAsync(
                     request.Email.Id,
                     cancellationToken
                 );

            Interlocuteur interlocuteur = await _courtiersServices
                .GetInterlocuteurByIdAsync(
                    email.InterlocuteurId,
                    cancellationToken
                );

            if (interlocuteur.EstSupprime)
            {
                throw new ArgumentException("L'interlocuteur a été supprimé");
            }

            if (interlocuteur.Statut == InterlocuteurStatut.Inactif)
            {
                throw new ArgumentException("L'interlocuteur a été désactivé");
            }

            if (email.Fonction != request.Email.Fonction)
                throw new Exception("On ne peut pas modifier la fonction de l'email");

            InterlocuteurEmail coordonnees = await _courtiersServices
                .UpdateInterlocuteurEmailAsync(
                    request.Email,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return coordonnees;
        }
    }
}