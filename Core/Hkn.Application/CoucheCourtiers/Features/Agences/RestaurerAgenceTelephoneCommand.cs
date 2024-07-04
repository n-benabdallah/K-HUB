using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Agences;
public class RestaurerAgenceTelephoneCommand : IRequest<AgenceTelephone>
{
    public required Guid TelephoneId { get; set; }

    private class Handler : IRequestHandler<RestaurerAgenceTelephoneCommand, AgenceTelephone>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<AgenceTelephone> Handle(RestaurerAgenceTelephoneCommand request, CancellationToken cancellationToken)
        {
            AgenceTelephone telephone = await _courtiersServices
                .GetAgenceTelephoneByIdAsync(
                    request.TelephoneId,
                    cancellationToken
                );

            Agence agence = await _courtiersServices
                .GetAgenceByIdAsync(
                    telephone.AgenceId,
                    cancellationToken
                );

            if (agence.EstSupprime && agence.SuppressionToken != telephone.SuppressionToken)
                throw new Exception("L'agence a été supprimée");

            AgenceTelephoneFiltre filtreCompteEquivalent = new AgenceTelephoneFiltre()
            {
                AgenceId = telephone.AgenceId,
                Fonction = telephone.Fonction,
                InclureSupprime = false
            };

            List<AgenceTelephone>? comptesEquivalents = await _courtiersServices
                .FilterAgenceTelephonesAsync(
                    filtreCompteEquivalent,
                    cancellationToken
                );

            if (comptesEquivalents.Count() == 0 || telephone.Fonction is TelephoneFonction.Supplementaire)
            {
                // Si un compte équivalent existe on ne va pas restorer mais on ne met pas d'erreur pour ne pas bloquer les processus en cascade etc
                telephone = await _courtiersServices
                .SoftRestoreAgenceTelephoneAsync(
                    request.TelephoneId,
                    cancellationToken);
            }

            _ = await _context.SaveChangesAsync(cancellationToken);

            return telephone;
        }
    }
}