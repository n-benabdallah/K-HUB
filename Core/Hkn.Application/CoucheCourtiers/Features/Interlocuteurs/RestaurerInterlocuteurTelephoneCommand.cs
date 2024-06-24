using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
public class RestaurerInterlocuteurTelephoneCommand : IRequest<InterlocuteurTelephone>
{
    public required Guid TelephoneId { get; set; }

    private class Handler : IRequestHandler<RestaurerInterlocuteurTelephoneCommand, InterlocuteurTelephone>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<InterlocuteurTelephone> Handle(RestaurerInterlocuteurTelephoneCommand request, CancellationToken cancellationToken)
        {
            InterlocuteurTelephone telephone = await _courtiersServices
                .GetInterlocuteurTelephoneByIdAsync(
                    request.TelephoneId,
                    cancellationToken
                );

            Interlocuteur interlocuteur = await _courtiersServices
                .GetInterlocuteurByIdAsync(
                    telephone.InterlocuteurId,
                    cancellationToken
                );

            if (interlocuteur.EstSupprime && interlocuteur.SuppressionToken != telephone.SuppressionToken)
                throw new Exception("L'interlocuteur a été supprimée");

            if (interlocuteur.Telephones == null)
                throw new Exception("Les telephones de l'interlocuteur n'ont pas été retrouvés");

            InterlocuteurTelephone? compteEquivalent = interlocuteur.Telephones.FirstOrDefault(e => e.Fonction == telephone.Fonction && e.EstSupprime == false && e.Fonction != TelephoneFonction.Supplementaire);

            if (compteEquivalent == null)
            {
                // Si un compte équivalent existe on ne va pas restorer mais on ne met pas d'erreur pour ne pas bloquer les processus en cascade etc
                telephone = await _courtiersServices
                .SoftRestoreInterlocuteurTelephoneAsync(
                    request.TelephoneId,
                    cancellationToken);
            }

            _ = await _context.SaveChangesAsync(cancellationToken);

            return telephone;
        }
    }
}