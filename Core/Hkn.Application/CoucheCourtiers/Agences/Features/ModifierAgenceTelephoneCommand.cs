using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class ModifierAgenceTelephoneCommand : IRequest<AgenceTelephone>
{
    public required AgenceTelephone Telephone { get; set; }

    private class Handler : IRequestHandler<ModifierAgenceTelephoneCommand, AgenceTelephone>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<AgenceTelephone> Handle(ModifierAgenceTelephoneCommand request, CancellationToken cancellationToken)
        {
            AgenceTelephone telephone = await _courtiersServices
                 .GetAgenceTelephoneByIdAsync(
                     request.Telephone.Id,
                     cancellationToken
                 );

            if (telephone.Fonction != request.Telephone.Fonction)
            {
                throw new Exception("On ne peut pas modifier la fonction du telephone");
            }

            AgenceTelephone coordonnees = await _courtiersServices
                .UpdateAgenceTelephoneAsync(
                    request.Telephone,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return coordonnees;
        }
    }
}