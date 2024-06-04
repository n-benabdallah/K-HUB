using AutoMapper;
using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class AjouterAgenceEmailCommand : IRequest<AgenceEmail>
{
    public required Guid AgenceId { get; set; }
    public required string Libelle { get; set; }
    public required string AdresseMail { get; set; }
    public required EmailFonction Fonction { get; set; }

    private class Handler : IRequestHandler<AjouterAgenceEmailCommand, AgenceEmail>
    {
        private readonly IHokenDbContext _context;
        private readonly IMapper _mapper;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, IMapper mapper, ICourtierService courtierService)
        {
            _context = context;
            _mapper = mapper;
            _courtiersServices = courtierService;
        }

        public async Task<AgenceEmail> Handle(AjouterAgenceEmailCommand request, CancellationToken cancellationToken)
        {
            Agence agence = await _courtiersServices
                 .GetAgenceIdAsync(
                     request.AgenceId,
                     cancellationToken
                 );

            bool estSupprimee = await _courtiersServices
                .IsAgenceDeletedAsync(
                    agence.Id,
                    cancellationToken
                );

            if (estSupprimee)
            {
                throw new Exception("L'agence a été supprimée");
            }

            if (request.Fonction is EmailFonction.Defaut or EmailFonction.BordereauCommissions or EmailFonction.Affichage)
            {
                if (agence.Emails!.Any(x => x.Fonction == request.Fonction))
                    throw new Exception("Un autre email ayant la même fonction existe déjà.");
            }

            AgenceEmail dtoEmail = _mapper.Map<AgenceEmail>(request);

            AgenceEmail email = await _courtiersServices
                 .AddEmailAsync(
                     dtoEmail,
                     request.AgenceId,
                     cancellationToken
                 );

            _ = await _context.SaveChangesAsync(cancellationToken);

            return email;
        }
    }
}
