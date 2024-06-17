using AutoMapper;
using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class AjouterAgenceTelephoneCommand : IRequest<AgenceTelephone>
{
    public required Guid AgenceId { get; set; }
    public required string Libelle { get; set; }
    public required string NumeroTelephone { get; set; }
    public required TelephoneFonction Fonction { get; set; }

    private class Handler : IRequestHandler<AjouterAgenceTelephoneCommand, AgenceTelephone>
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

        public async Task<AgenceTelephone> Handle(AjouterAgenceTelephoneCommand request, CancellationToken cancellationToken)
        {
            Agence agence = await _courtiersServices
                 .GetAgenceByIdAsync(
                     request.AgenceId,
                     cancellationToken
                 );

            if (agence.EstSupprime)
            {
                throw new Exception("L'agence a été supprimée");
            }

            //if (agence.Telephones != null)
            //{
            //    AgenceTelephone? compteEquivalent = agence.Telephones.FirstOrDefault(e => request.Fonction != TelephoneFonction.Supplementaire && e.Fonction == request.Fonction && e.EstSupprime == false);

            //    if (compteEquivalent != null)
            //    {
            //        throw new Exception("Un autre téléphone ayant la même fonction existe déjà.");
            //    }
            //}
            if (request.Fonction is TelephoneFonction.Defaut or TelephoneFonction.Affichage)
            {
                if (agence.Telephones != null && agence.Telephones.Any(x => x.Fonction == request.Fonction && x.EstSupprime == false))
                    throw new Exception("Un autre telephone ayant la même fonction existe déjà.");
            }

            AgenceTelephone dtoTelephone = _mapper.Map<AgenceTelephone>(request);

            AgenceTelephone telephone = await _courtiersServices
                 .AddAgenceTelephoneAsync(
                     dtoTelephone,
                     cancellationToken
                 );

            _ = await _context.SaveChangesAsync(cancellationToken);

            return telephone;
        }
    }
}
