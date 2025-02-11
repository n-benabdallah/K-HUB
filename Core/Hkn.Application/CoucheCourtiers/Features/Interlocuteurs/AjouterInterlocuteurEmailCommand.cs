using AutoMapper;
using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
public class AjouterInterlocuteurEmailCommand : IRequest<InterlocuteurEmail>
{
    public required Guid InterlocuteurId { get; set; }
    public required string Libelle { get; set; }
    public required string AdresseMail { get; set; }
    public required EmailFonction Fonction { get; set; }

    private class Handler : IRequestHandler<AjouterInterlocuteurEmailCommand, InterlocuteurEmail>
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

        public async Task<InterlocuteurEmail> Handle(AjouterInterlocuteurEmailCommand request, CancellationToken cancellationToken)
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

            if (request.Fonction is EmailFonction.Defaut or EmailFonction.BordereauCommissions or EmailFonction.Affichage)
            {
                InterlocuteurEmailFiltre filtreCompteEquivalent = new InterlocuteurEmailFiltre()
                {
                    InterlocuteurId = request.InterlocuteurId,
                    Fonction = request.Fonction,
                    InclureSupprime = false
                };

                List<InterlocuteurEmail>? comptesEquivalents = await _courtiersServices
                    .FilterInterlocuteurEmailsAsync(
                        filtreCompteEquivalent,
                        cancellationToken
                    );

                if (comptesEquivalents.Any())
                {
                    throw new Exception("Un autre email ayant la même fonction existe déjà.");
                }
            }

            InterlocuteurEmail dtoEmail = _mapper.Map<InterlocuteurEmail>(request);

            InterlocuteurEmail email = await _courtiersServices
                 .AddInterlocuteurEmailAsync(
                     dtoEmail,
                     cancellationToken
                 );

            _ = await _context.SaveChangesAsync(cancellationToken);

            return email;
        }
    }
}
