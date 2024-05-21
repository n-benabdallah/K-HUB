using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Enums;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class CreerAgenceCommand : IRequest<Agence>
{
    public required AgenceType Type { get; set; }
    public string? RaisonSociale { get; set; }
    public string? NomCommercial { get; set; }
    public string? Orias { get; set; }
    public string? Siren { get; set; }
    //public Guid? CompagnieId { get; set; }
    public required AgenceStatut Statut { get; set; }
    public int CapitalSocial { get; set; }
    public string? RCS { get; set; }

    private class Handler : IRequestHandler<CreerAgenceCommand, Agence>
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

        public async Task<Agence> Handle(CreerAgenceCommand request, CancellationToken cancellationToken)
        {
            Agence dtoAgence = _mapper.Map<Agence>(request);

            Agence agence = await _courtiersServices
                 .CreateAgenceAsync(
                     dtoAgence,
                     cancellationToken
                 );
            // TODO : revoir comment gérer le fait de créer un moment clé sans remplir le paramètre Agence?
            AgenceMomentCle dtoMoment = new AgenceMomentCle() { AgenceId = agence.Id, Date = DateTimeOffset.Now, Moment = MomentCle.Inscription };

            _ = await _courtiersServices
                .AddMomentCleAsync(
                    dtoMoment,
                    agence.Id,
                    cancellationToken);
            
            _ = await _context.SaveChangesAsync(cancellationToken);

            return agence;
        }
    }
}