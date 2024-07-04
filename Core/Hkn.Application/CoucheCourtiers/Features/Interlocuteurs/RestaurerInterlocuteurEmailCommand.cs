using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
public class RestaurerInterlocuteurEmailCommand : IRequest<InterlocuteurEmail>
{
    public required Guid EmailId { get; set; }

    private class Handler : IRequestHandler<RestaurerInterlocuteurEmailCommand, InterlocuteurEmail>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<InterlocuteurEmail> Handle(RestaurerInterlocuteurEmailCommand request, CancellationToken cancellationToken)
        {
            InterlocuteurEmail email = await _courtiersServices
                .GetInterlocuteurEmailByIdAsync(
                    request.EmailId,
                    cancellationToken
                );

            Interlocuteur interlocuteur = await _courtiersServices
                .GetInterlocuteurByIdAsync(
                    email.InterlocuteurId,
                    cancellationToken
                );

            if (interlocuteur.EstSupprime && interlocuteur.SuppressionToken != email.SuppressionToken)
                throw new Exception("L'interlocuteur a été supprimée");

            InterlocuteurEmailFiltre filtreCompteEquivalent = new InterlocuteurEmailFiltre()
            {
                InterlocuteurId = email.InterlocuteurId,
                Fonction = email.Fonction,
                InclureSupprime = false
            };

            List<InterlocuteurEmail>? comptesEquivalents = await _courtiersServices
                .FilterInterlocuteurEmailsAsync(
                    filtreCompteEquivalent,
                    cancellationToken
                );

            if (comptesEquivalents.Count() == 0 || email.Fonction is EmailFonction.Supplementaire)
            {
                // Si un compte équivalent existe on ne va pas restorer mais on ne met pas d'erreur pour ne pas bloquer les processus en cascade etc
                email = await _courtiersServices
                .SoftRestoreInterlocuteurEmailAsync(
                    request.EmailId,
                    cancellationToken);
            }

            _ = await _context.SaveChangesAsync(cancellationToken);

            return email;
        }
    }
}