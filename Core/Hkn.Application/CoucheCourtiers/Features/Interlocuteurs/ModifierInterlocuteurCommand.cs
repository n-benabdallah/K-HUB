using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Enums;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
public class ModifierInterlocuteurCommand : IRequest<Interlocuteur>
{
    public required Interlocuteur Interlocuteur { get; set; }

    private class Handler : IRequestHandler<ModifierInterlocuteurCommand, Interlocuteur>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<Interlocuteur> Handle(ModifierInterlocuteurCommand request, CancellationToken cancellationToken)
        {
            Interlocuteur interlocuteurDto = request.Interlocuteur;

            Interlocuteur interlocuteur = await _courtiersServices
                 .GetInterlocuteurByIdAsync(
                     request.Interlocuteur.Id,
                     cancellationToken
                 );

            if (interlocuteur.Statut == InterlocuteurStatut.Inactif)
            {
                throw new Exception("L'interlocuteur n'est pas actif");
            }

            Interlocuteur interlocuteurRes = await _courtiersServices
                .UpdateInterlocuteurAsync(
                    interlocuteurDto,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return interlocuteurRes;
        }
    }
}