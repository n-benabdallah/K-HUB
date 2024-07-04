using AutoMapper;
using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Agences;
public class AjouterAgenceCoordonneesBancairesCommand : IRequest<AgenceCoordonneesBancaires>
{
    public required Guid AgenceId { get; set; }
    public required CoordonneesBancairesType Type { get; set; }
    public required string Titulaire { get; set; }
    public required string Domiciliation { get; set; }
    public required string Iban { get; set; }
    public required string Bic { get; set; }

    private class Handler : IRequestHandler<AjouterAgenceCoordonneesBancairesCommand, AgenceCoordonneesBancaires>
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

        public async Task<AgenceCoordonneesBancaires> Handle(AjouterAgenceCoordonneesBancairesCommand request, CancellationToken cancellationToken)
        {
            Agence agence = await _courtiersServices
                .GetAgenceByIdAsync(
                    request.AgenceId,
                    cancellationToken
                );

            if (agence.EstSupprime)
                throw new Exception("L'agence a été supprimée");

            AgenceCoordonneesBancairesFiltre filtreCompteEquivalent = new AgenceCoordonneesBancairesFiltre()
            {
                AgenceId = request.AgenceId,
                InclureNonActif = false,
                Type = request.Type,
                InclureSupprime = false
            };

            List<AgenceCoordonneesBancaires>? comptesEquivalents = await _courtiersServices
                .FilterAgenceCoordonneesBancairesAsync(
                    filtreCompteEquivalent,
                    cancellationToken
                );

            if (comptesEquivalents.Any())
            {
                foreach (AgenceCoordonneesBancaires compte in comptesEquivalents)
                {
                    _ = await _courtiersServices
                    .DeactivateAgenceCoordonneesBancairesAsync(
                        compte.Id,
                        cancellationToken);
                }
            }

            AgenceCoordonneesBancaires dtoCoordonnees = _mapper.Map<AgenceCoordonneesBancaires>(request);

            AgenceCoordonneesBancaires coordonnees = await _courtiersServices
                .AddAgenceCoordonneesBancairesAsync(
                    dtoCoordonnees,
                    cancellationToken
                );

            _ = await _courtiersServices
                    .ReactivateAgenceCoordonneesBancairesAsync(
                        coordonnees.Id,
                        cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return coordonnees;
        }
    }
}