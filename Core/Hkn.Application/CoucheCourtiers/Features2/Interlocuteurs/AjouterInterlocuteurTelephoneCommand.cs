using AutoMapper;
using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
public class AjouterInterlocuteurTelephoneCommand : IRequest<InterlocuteurTelephone>
{
    public required Guid InterlocuteurId { get; set; }
    public required string Libelle { get; set; }
    public required string NumeroTelephone { get; set; }
    public required TelephoneFonction Fonction { get; set; }

    private class Handler : IRequestHandler<AjouterInterlocuteurTelephoneCommand, InterlocuteurTelephone>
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

        public async Task<InterlocuteurTelephone> Handle(AjouterInterlocuteurTelephoneCommand request, CancellationToken cancellationToken)
        {
            Interlocuteur interlocuteur = await _courtiersServices
                 .GetInterlocuteurByIdAsync(
                     request.InterlocuteurId,
                     cancellationToken
                 );

            if (interlocuteur.EstSupprime)
            {
                throw new Exception("L'interlocuteur a été supprimé");
            }

            if (interlocuteur.Statut == Enums.InterlocuteurStatut.Inactif)
            {
                throw new Exception("L'interlocuteur est inactif");
            }

            if (request.Fonction is TelephoneFonction.Defaut or TelephoneFonction.Affichage)
            {
                InterlocuteurTelephoneFiltre filtreCompteEquivalent = new InterlocuteurTelephoneFiltre()
                {
                    InterlocuteurId = request.InterlocuteurId,
                    Fonction = request.Fonction,
                    InclureSupprime = false
                };

                List<InterlocuteurTelephone>? comptesEquivalents = await _courtiersServices
                    .FilterInterlocuteurTelephonesAsync(
                        filtreCompteEquivalent,
                        cancellationToken
                    );

                if (comptesEquivalents.Any())
                {
                    throw new Exception("Un autre telephone ayant la même fonction existe déjà.");
                }
            }

            InterlocuteurTelephone dtoTelephone = _mapper.Map<InterlocuteurTelephone>(request);

            InterlocuteurTelephone telephone = await _courtiersServices
                 .AddInterlocuteurTelephoneAsync(
                     dtoTelephone,
                     cancellationToken
                 );

            _ = await _context.SaveChangesAsync(cancellationToken);

            return telephone;
        }
    }
}
