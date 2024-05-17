using AutoMapper;
using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class AjouterTelephoneCommand : IRequest<AgenceTelephone>
{
    public required Guid AgenceId { get; set; }
    public required string Libelle { get; set; }
    public required int NumeroTelephone { get; set; }
    public required TelephoneFonction Fonction { get; set; }

    private class Handler : IRequestHandler<AjouterTelephoneCommand, AgenceTelephone>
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

        public async Task<AgenceTelephone> Handle(AjouterTelephoneCommand request, CancellationToken cancellationToken)
        {
            Agence agence = await _courtiersServices
                 .GetAgenceIdAsync(
                     request.AgenceId,
                     cancellationToken
                 );

            //List<AgenceTelephone> listeTelephones = await _courtiersServices
            //     .ListTelephonesIdsAsync(
            //         agence.TelephonesIds,
            //         cancellationToken
            //     );

            //List<AgenceTelephone> telephoneEquivalent = listeTelephones.Where(e => e.AgenceId == request.AgenceId && request.Fonction != TelephoneFonction.Supplementaire && e.Fonction == request.Fonction).ToList();
            //if (telephoneEquivalent.Count != 0)
            //{
            //    throw new Exception("Un autre numéro de téléphone ayant la même fonction existe déjà.");
            //}

            AgenceTelephone dtoTelephone = _mapper.Map<AgenceTelephone>(request);

            AgenceTelephone telephone = await _courtiersServices
                 .AddTelephoneAsync(
                     dtoTelephone,
                     request.AgenceId,
                     cancellationToken
                 );

            //agence.TelephonesIds?.Add(telephone.Id);

            //_ = await _courtiersServices
            //    .UpdateAgenceAsync(
            //        agence,
            //        cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return telephone;
        }
    }
}
