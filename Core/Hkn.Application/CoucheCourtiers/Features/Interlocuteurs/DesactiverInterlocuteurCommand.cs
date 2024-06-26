using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Enums;
using Hkn.Application.CoucheCourtiers.Interfaces;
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
            Interlocuteur interlocuteurDto = await _courtiersServices
                 .GetInterlocuteurByIdAsync(
                     request.InterlocuteurId,
                     cancellationToken
                 );

            if (interlocuteurDto.EstSupprime)
            {
                throw new Exception("L'interlocuteur a été supprimé");
            }

            if (interlocuteurDto.Statut is InterlocuteurStatut.Inactif)
            {
                throw new Exception("L'interlocuteur a déjà été désactivé");
            }

            interlocuteurDto.Statut = InterlocuteurStatut.Inactif;

            Interlocuteur interlocuteur = await _courtiersServices
                .UpdateInterlocuteurAsync(
                    interlocuteurDto,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return interlocuteur;
        }
    }
}
