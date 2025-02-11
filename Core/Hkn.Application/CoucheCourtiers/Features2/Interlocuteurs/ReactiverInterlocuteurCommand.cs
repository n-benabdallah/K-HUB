using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Enums;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
public class ReactiverInterlocuteurCommand : IRequest<Interlocuteur>
{
    public required Guid InterlocuteurId { get; set; }

    private class Handler : IRequestHandler<ReactiverInterlocuteurCommand, Interlocuteur>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<Interlocuteur> Handle(ReactiverInterlocuteurCommand request, CancellationToken cancellationToken)
        {
            Interlocuteur agenceDto = await _courtiersServices
                 .GetInterlocuteurByIdAsync(
                     request.InterlocuteurId,
                     cancellationToken
                 );

            if (agenceDto.Statut is InterlocuteurStatut.Actif)
            {
                throw new Exception("L'interlocuteur est déjà actif");
            }                

            agenceDto.Statut = InterlocuteurStatut.Actif;

            Interlocuteur agence = await _courtiersServices
                .UpdateInterlocuteurAsync(
                    agenceDto,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return agence;
        }
    }
}
