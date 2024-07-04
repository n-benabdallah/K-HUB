using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Enums;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Agences;
public class ActiverAgenceCommand : IRequest<Agence>
{
    public required Guid AgenceId { get; set; }

    private class Handler : IRequestHandler<ActiverAgenceCommand, Agence>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<Agence> Handle(ActiverAgenceCommand request, CancellationToken cancellationToken)
        {
            Agence agenceDto = await _courtiersServices
                 .GetAgenceByIdAsync(
                     request.AgenceId,
                     cancellationToken
                 );

            if (agenceDto.Statut is AgenceStatut.Actif)
                throw new Exception("L'agence est déjà active");

            if (agenceDto.Statut is AgenceStatut.Radie)
                throw new Exception("L'agence est radiée");

            List<AgenceMomentCle> activationPrecedente = await _courtiersServices
                .FilterAgenceMomentsClesAsync(
                    new AgenceMomentCleFiltre() { AgenceId = request.AgenceId, Moment = AgenceEvenement.Activation },
                    cancellationToken
                );

            agenceDto.Statut = AgenceStatut.Actif;

            Agence agence = await _courtiersServices
                .UpdateAgenceAsync(
                    agenceDto,
                    cancellationToken);

            if (activationPrecedente.Any())
            {
                AgenceMomentCle dtoMoment = new AgenceMomentCle() { AgenceId = agence.Id, EvenementDate = DateTimeOffset.Now, Evenement = AgenceEvenement.Reactivation };//, Agence = agence };

                _ = await _courtiersServices
                    .AddAgenceMomentCleAsync(
                        dtoMoment,
                        cancellationToken);
            }
            else
            {
                AgenceMomentCle dtoMoment = new AgenceMomentCle() { AgenceId = agence.Id, EvenementDate = DateTimeOffset.Now, Evenement = AgenceEvenement.Activation };//, Agence = agence };

                _ = await _courtiersServices
                    .AddAgenceMomentCleAsync(
                        dtoMoment,
                        cancellationToken);
            }

            _ = await _context.SaveChangesAsync(cancellationToken);

            return agence;
        }
    }
}