using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Enums;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Agences;
public class AjouterAgenceCommand : IRequest<Agence>
{
    public required AgenceType Type { get; set; }
    public required string RaisonSociale { get; set; }
    public string? NomCommercial { get; set; }
    public required string Orias { get; set; }
    public required string Siren { get; set; }
    public Guid? CompagnieId { get; set; }
    public AgenceStatut Statut { get; set; } = AgenceStatut.Inscrit;
    public int? CapitalSocial { get; set; }
    public string? RCS { get; set; }

    private class Handler : IRequestHandler<AjouterAgenceCommand, Agence>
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

        public async Task<Agence> Handle(AjouterAgenceCommand request, CancellationToken cancellationToken)
        {
            Agence dtoAgence = _mapper.Map<Agence>(request);

            if (request.NomCommercial == null || request.NomCommercial.Replace(" ", "") == string.Empty)
                dtoAgence.NomCommercial = request.RaisonSociale;

            if (request.CompagnieId != null)
                _ = _courtiersServices.GetCompagnieByIdAsync(request.CompagnieId.Value, cancellationToken);

            Agence agence = await _courtiersServices
                 .CreateAgenceAsync(
                     dtoAgence,
                     cancellationToken
                 );

            AgenceMomentCle dtoMoment = new AgenceMomentCle() { AgenceId = agence.Id, EvenementDate = DateTimeOffset.Now, Evenement = AgenceEvenement.Inscription }; //, Agence = agence };

            _ = await _courtiersServices
                .AddAgenceMomentCleAsync(
                    dtoMoment,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return agence;
        }
    }
}