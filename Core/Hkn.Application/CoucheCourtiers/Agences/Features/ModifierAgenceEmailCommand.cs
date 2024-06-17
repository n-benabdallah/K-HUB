using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class ModifierAgenceEmailCommand : IRequest<AgenceEmail>
{
    public required AgenceEmail Email { get; set; }

    private class Handler : IRequestHandler<ModifierAgenceEmailCommand, AgenceEmail>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<AgenceEmail> Handle(ModifierAgenceEmailCommand request, CancellationToken cancellationToken)
        {
            AgenceEmail email = await _courtiersServices
                 .GetAgenceEmailByIdAsync(
                     request.Email.Id,
                     cancellationToken
                 );

            if (email.Fonction != request.Email.Fonction)
            {
                throw new Exception("On ne peut pas modifier la fonction de l'email");
            }

            AgenceEmail coordonnees = await _courtiersServices
                .UpdateAgenceEmailAsync(
                    request.Email,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return coordonnees;
        }
    }
}