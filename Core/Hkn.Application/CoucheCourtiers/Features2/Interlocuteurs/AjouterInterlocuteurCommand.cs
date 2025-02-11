using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Enums;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
public class AjouterInterlocuteurCommand : IRequest<Interlocuteur>
{
    public required Guid AgenceId { get; set; }
    public required string Nom { get; set; }
    public required string Prenom { get; set; }
    public InterlocuteurCivilite Civilite { get; set; }
    public required InterlocuteurRole Role { get; set; }
    public InterlocuteurStatut Statut { get; set; } = InterlocuteurStatut.Actif;

    private class Handler : IRequestHandler<AjouterInterlocuteurCommand, Interlocuteur>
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

        public async Task<Interlocuteur> Handle(AjouterInterlocuteurCommand request, CancellationToken cancellationToken)
        {
            Agence agence = await _courtiersServices
                 .GetAgenceByIdAsync(
                     request.AgenceId,
                     cancellationToken
                 );

            if (agence.EstSupprime)
                throw new Exception("L'agence a été supprimée");

            Interlocuteur dtoInterlocuteur = _mapper.Map<Interlocuteur>(request);
            // TODO : bloquer la création de 2 représentatns légaux actifs en meme temps 
            Interlocuteur interlocuteur = await _courtiersServices
                 .CreateInterlocuteurAsync(
                     dtoInterlocuteur,
                     cancellationToken
                 );
                
            _ = await _context.SaveChangesAsync(cancellationToken);

            return interlocuteur;
        }
    }
}