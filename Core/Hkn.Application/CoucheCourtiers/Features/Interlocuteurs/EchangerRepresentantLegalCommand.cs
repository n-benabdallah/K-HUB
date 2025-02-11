using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Enums;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
public class EchangerRepresentantLegalCommand : IRequest<Interlocuteur>
{
    public required Guid AncienRepresentantLegalId {  get; set; }
    public required Guid NouveauRepresentantLegalId {  get; set; }
    private class Handler : IRequestHandler<EchangerRepresentantLegalCommand, Interlocuteur>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<Interlocuteur> Handle(EchangerRepresentantLegalCommand request, CancellationToken cancellationToken)
        {
            // TODO : bloquer la commande si une seule des deux requetes passe ?
            Interlocuteur ancienRepresentant = await _courtiersServices
                 .GetInterlocuteurByIdAsync(
                     request.AncienRepresentantLegalId,
                     cancellationToken
                 );

            Interlocuteur nouveauRepresentant = await _courtiersServices
                 .GetInterlocuteurByIdAsync(
                     request.NouveauRepresentantLegalId,
                     cancellationToken
                 );

            if (nouveauRepresentant.Statut == InterlocuteurStatut.Inactif)
            {
                throw new Exception("L'interlocuteur n'est pas actif");
            }

            ancienRepresentant.Role = InterlocuteurRole.Collaborateur;
            nouveauRepresentant.Role = InterlocuteurRole.RepresentantLegal;

            await _courtiersServices
                .UpdateInterlocuteurAsync(
                    ancienRepresentant,
                    cancellationToken);
            
            Interlocuteur interlocuteurRes = await _courtiersServices
                .UpdateInterlocuteurAsync(
                    nouveauRepresentant,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return interlocuteurRes;
        }
    }
}
