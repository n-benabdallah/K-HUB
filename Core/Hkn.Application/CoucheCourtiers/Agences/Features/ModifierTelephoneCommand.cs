using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class ModifierTelephoneCommand : IRequest<AgenceTelephone>
{
    public required AgenceTelephone Telephone { get; set; }

    private class Handler : IRequestHandler<ModifierTelephoneCommand, AgenceTelephone>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<AgenceTelephone> Handle(ModifierTelephoneCommand request, CancellationToken cancellationToken)
        {
            Agence agence = await _courtiersServices
                 .GetAgenceIdAsync(
                     request.Telephone.AgenceId,
                     cancellationToken
                 );

            if (agence.Telephones != null)
            {
                List<AgenceTelephone> compteEquivalent = agence.Telephones.Where(e => request.Telephone.Fonction != TelephoneFonction.Supplementaire && e.Fonction == request.Telephone.Fonction && e.Id != request.Telephone.Id).ToList();
                if (compteEquivalent.Count != 0)
                {
                    throw new Exception("Un autre téléphone ayant la même fonction existe déjà.");
                }
            }

            AgenceTelephone dtoTelephone = request.Telephone;

            AgenceTelephone coordonnees = await _courtiersServices
                .UpdateTelephoneAsync(
                    dtoTelephone,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return coordonnees;
        }
    }
}