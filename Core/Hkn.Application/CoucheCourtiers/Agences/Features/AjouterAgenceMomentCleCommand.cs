using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Enums;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class AjouterAgenceMomentCleCommand : IRequest<Models.AgenceMomentCle>
{
    public required Guid AgenceId { get; set; }
    public required AgenceEvenement Moment { get; set; }
    public DateTimeOffset Date { get; set; } = DateTimeOffset.Now;

    private class Handler : IRequestHandler<AjouterAgenceMomentCleCommand, Models.AgenceMomentCle>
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

        public async Task<Models.AgenceMomentCle> Handle(AjouterAgenceMomentCleCommand request, CancellationToken cancellationToken)
        {
            Agence agence = await _courtiersServices
                 .GetAgenceIdAsync(
                     request.AgenceId,
                     cancellationToken
                 );

            List<Models.AgenceMomentCle>? listeMomentsCles = await _courtiersServices
                     .GetMomentsClesAgenceAsync(
                         agence.Id,
                         cancellationToken
                     );

            if(listeMomentsCles == null && request.Moment != AgenceEvenement.Inscription)
            {
                throw new ArgumentException("L'agence n'a pas de date d'inscription");
            }

            if(listeMomentsCles != null)
            {
                Models.AgenceMomentCle? inscription = listeMomentsCles.FirstOrDefault(e => e.Moment == AgenceEvenement.Inscription);

                Models.AgenceMomentCle? activation = listeMomentsCles.FirstOrDefault(e => e.Moment == AgenceEvenement.Activation);
                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                               
                if (inscription == null)
                {
                    throw new ArgumentException("L'agence doit avoir une date d'inscription");
                }
                else if (request.Moment == AgenceEvenement.Inscription)
                {
                    throw new ArgumentException("L'agence a déjà une date d'inscription"); 
                }

                if (activation == null && request.Moment != AgenceEvenement.Activation)
                {
                    throw new ArgumentException("L'agence doit avoir une date d'activation.");
                }

                if (activation != null && request.Moment == AgenceEvenement.Activation)
                {
                    throw new ArgumentException("L'agence a déjà une date d'activation.");
                }

                if (request.Date < inscription.EvenementDate)
                {
                    throw new ArgumentException("On ne peut pas avoir un moment clé antérieur à la date d'inscription de l'agence.");
                }
            }

            Models.AgenceMomentCle dtoMomentCle = _mapper.Map<Models.AgenceMomentCle>(request);

            Models.AgenceMomentCle momentCle = await _courtiersServices
                 .AddMomentCleAsync(
                     dtoMomentCle,
                     request.AgenceId,
                     cancellationToken
                 );

            //agence.MomentsClesIds?.Add(momentCle.Id);

            //_ = await _courtiersServices
            //    .UpdateAgenceAsync(
            //        agence,
            //        cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return momentCle;
        }
    }
}