using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Enums;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class ReactiverAgenceCommand : IRequest<Agence>
{
    public required Guid AgenceId { get; set; }

    private class Handler : IRequestHandler<ReactiverAgenceCommand, Agence>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<Agence> Handle(ReactiverAgenceCommand request, CancellationToken cancellationToken)
        {
            Agence agenceDto = await _courtiersServices
                 .GetAgenceByIdAsync(
                     request.AgenceId,
                     cancellationToken
                 );

            if (agenceDto.Statut is AgenceStatut.Actif)
            {
                throw new Exception("L'agence est déjà active");
            }
            
            if (agenceDto.Statut is AgenceStatut.Radie)
            {
                throw new Exception("L'agence est radiée");
            }

            agenceDto.Statut = AgenceStatut.Actif;

            Agence agence = await _courtiersServices
                .UpdateAgenceAsync(
                    agenceDto,
                    cancellationToken);

            AgenceMomentCle dtoMoment = new AgenceMomentCle() { AgenceId = agence.Id, EvenementDate = DateTimeOffset.Now, Evenement = AgenceEvenement.Reactivation, Agence = agence };

            _ = await _courtiersServices
                .AddAgenceMomentCleAsync(
                    dtoMoment,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return agence;
        }
    }
}