using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Enums;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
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
                 .GetAgenceIdAsync(
                     request.AgenceId,
                     cancellationToken
                 );

            List<AgenceMomentCle> activationPrecedente = await _courtiersServices
                 .FilterMomentsClesAsync(
                     new AgenceMomentCleFiltre() { AgenceId = request.AgenceId , Moment = MomentCle.Activation},
                     cancellationToken
                 );         

            if (agenceDto.Statut is AgenceStatut.Actif or AgenceStatut.Radie)
            {
                throw new Exception("L'agence est déjà active ou radiée");
            }

            agenceDto.Statut = AgenceStatut.Actif;

            Agence agence = await _courtiersServices
                .UpdateAgenceAsync(
                    agenceDto,
                    cancellationToken);

            if (activationPrecedente.Any())
            {
                AgenceMomentCle dtoMoment = new AgenceMomentCle() { AgenceId = agence.Id, Date = DateTimeOffset.Now, Moment = MomentCle.Reactivation };

                _ = await _courtiersServices
                    .AddMomentCleAsync(
                        dtoMoment,
                        agence.Id,
                        cancellationToken);
            } 
            else
            {
                AgenceMomentCle dtoMoment = new AgenceMomentCle() { AgenceId = agence.Id, Date = DateTimeOffset.Now, Moment = MomentCle.Activation };

                _ = await _courtiersServices
                    .AddMomentCleAsync(
                        dtoMoment,
                        agence.Id,
                        cancellationToken);

            }
            
            _ = await _context.SaveChangesAsync(cancellationToken);

            return agence;
        }
    }
}