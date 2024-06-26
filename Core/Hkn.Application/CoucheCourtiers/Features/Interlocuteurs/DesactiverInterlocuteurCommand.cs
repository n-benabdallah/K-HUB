using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Enums;
using Hkn.Application.CoucheCourtiers.Features.Agences;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
public class DesactiverInterlocuteurCommand : IRequest<Interlocuteur>
{
    public required Guid InterlocuteurId { get; set; }

    private class Handler : IRequestHandler<DesactiverInterlocuteurCommand, Interlocuteur>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<Interlocuteur> Handle(DesactiverInterlocuteurCommand request, CancellationToken cancellationToken)
        {
            Interlocuteur agenceDto = await _courtiersServices
                 .GetInterlocuteurByIdAsync(
                     request.InterlocuteurId,
                     cancellationToken
                 );

            if (agenceDto.Statut is InterlocuteurStatut.Inactif)
                throw new Exception("L'interlocuteur a déjà été désactivé");

            agenceDto.Statut = InterlocuteurStatut.Inactif;

            Interlocuteur agence = await _courtiersServices
                .UpdateInterlocuteurAsync(
                    agenceDto,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return agence;
        }
    }
}
