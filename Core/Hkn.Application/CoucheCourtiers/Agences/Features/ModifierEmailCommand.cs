using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class ModifierEmailCommand : IRequest<AgenceEmail>
{
    public required AgenceEmail Email { get; set; }

    private class Handler : IRequestHandler<ModifierEmailCommand, AgenceEmail>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<AgenceEmail> Handle(ModifierEmailCommand request, CancellationToken cancellationToken)
        {
            AgenceEmail agenceEmail = await _courtiersServices
                 .GetEmailIdAsync(
                     request.Email.Id,
                     cancellationToken
                 );

            if(agenceEmail == null)
            {
                throw new Exception();
            }

            if (request.Email.Fonction is EmailFonction.Defaut or EmailFonction.BordereauCommissions or EmailFonction.Affichage)
            {
                if (agenceEmail.Agence.Emails!.Any(x => x.Id != request.Email.Id && agenceEmail.Fonction == request.Email.Fonction))
                    throw new Exception();
            }

            AgenceEmail dtoEmail = request.Email;

            AgenceEmail coordonnees = await _courtiersServices
                .UpdateEmailAsync(
                    dtoEmail,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return coordonnees;
        }
    }
}