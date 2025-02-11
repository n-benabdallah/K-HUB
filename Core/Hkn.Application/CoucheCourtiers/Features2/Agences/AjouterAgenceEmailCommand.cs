using AutoMapper;
using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Agences;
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
                 .GetAgenceByIdAsync(
                     request.AgenceId,
                     cancellationToken
                 );

            if (agence.EstSupprime)
                throw new Exception("L'agence a été supprimée");

            if (request.Fonction is EmailFonction.Defaut or EmailFonction.BordereauCommissions or EmailFonction.Affichage)
            {
                AgenceEmailFiltre filtreCompteEquivalent = new AgenceEmailFiltre()
                {
                    AgenceId = request.AgenceId,
                    Fonction = request.Fonction,
                    InclureSupprime = false
                };

                List<AgenceEmail>? comptesEquivalents = await _courtiersServices
                    .FilterAgenceEmailsAsync(
                        filtreCompteEquivalent,
                        cancellationToken
                    );

                if (comptesEquivalents.Any())
                {
                    throw new Exception("Un autre email ayant la même fonction existe déjà.");
                }
            }

            AgenceEmail dtoEmail = _mapper.Map<AgenceEmail>(request);

            AgenceEmail email = await _courtiersServices
                 .AddAgenceEmailAsync(
                     dtoEmail,
                     cancellationToken
                 );

            _ = await _context.SaveChangesAsync(cancellationToken);

            return email;
        }
    }
}
