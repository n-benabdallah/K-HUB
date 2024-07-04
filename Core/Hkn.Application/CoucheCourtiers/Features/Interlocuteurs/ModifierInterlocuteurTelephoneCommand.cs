using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Enums;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
public class ModifierInterlocuteurTelephoneCommand : IRequest<InterlocuteurTelephone>
{
    public required InterlocuteurTelephone Telephone { get; set; }

    private class Handler : IRequestHandler<ModifierInterlocuteurTelephoneCommand, InterlocuteurTelephone>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<InterlocuteurTelephone> Handle(ModifierInterlocuteurTelephoneCommand request, CancellationToken cancellationToken)
        {
            InterlocuteurTelephone telephone = await _courtiersServices
                 .GetInterlocuteurTelephoneByIdAsync(
                     request.Telephone.Id,
                     cancellationToken
                 );

            Interlocuteur interlocuteur = await _courtiersServices
                .GetInterlocuteurByIdAsync(
                    telephone.InterlocuteurId,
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

            if (telephone.Fonction != request.Telephone.Fonction)
                throw new Exception("On ne peut pas modifier la fonction du telephone");

            InterlocuteurTelephone coordonnees = await _courtiersServices
                .UpdateInterlocuteurTelephoneAsync(
                    request.Telephone,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return coordonnees;
        }
    }
}