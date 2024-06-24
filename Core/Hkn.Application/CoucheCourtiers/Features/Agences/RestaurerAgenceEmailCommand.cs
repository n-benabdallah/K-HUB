using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Agences;
public class RestaurerAgenceEmailCommand : IRequest<AgenceEmail>
{
    public required Guid EmailId { get; set; }

    private class Handler : IRequestHandler<RestaurerAgenceEmailCommand, AgenceEmail>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<AgenceEmail> Handle(RestaurerAgenceEmailCommand request, CancellationToken cancellationToken)
        {
            AgenceEmail email = await _courtiersServices
                .GetAgenceEmailByIdAsync(
                    request.EmailId,
                    cancellationToken
                );

            Agence agence = await _courtiersServices
                .GetAgenceByIdAsync(
                    email.AgenceId,
                    cancellationToken
                );

            if (agence.EstSupprime && agence.SuppressionToken != email.SuppressionToken)
                throw new Exception("L'agence a été supprimée");

            if (agence.Emails == null)
                throw new Exception("Les emails de l'agence n'ont pas été retrouvés");

            AgenceEmail? compteEquivalent = agence.Emails.FirstOrDefault(e => e.Fonction == email.Fonction && e.EstSupprime == false && e.Fonction != EmailFonction.Supplementaire);

            if (compteEquivalent == null)
            {
                // Si un compte équivalent existe on ne va pas restorer mais on ne met pas d'erreur pour ne pas bloquer les processus en cascade etc
                email = await _courtiersServices
                .SoftRestoreAgenceEmailAsync(
                    request.EmailId,
                    cancellationToken);
            }

            _ = await _context.SaveChangesAsync(cancellationToken);

            return email;
        }
    }
}