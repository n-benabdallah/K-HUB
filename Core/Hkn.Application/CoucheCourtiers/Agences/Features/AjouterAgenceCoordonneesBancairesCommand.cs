using AutoMapper;
using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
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
            {
                throw new Exception("L'agence a été supprimée");
            }

            if (agence.CoordonneesBancaires != null)
            {
                AgenceCoordonneesBancaires? compteEquivalent = agence.CoordonneesBancaires.FirstOrDefault(e => e.EstActif && e.Type == request.Type && e.EstSupprime == false);
                if (compteEquivalent != null)
                {
                    _ = await _courtiersServices
                    .DeactivateAgenceCoordonneesBancairesAsync(
                        compteEquivalent.Id,
                        cancellationToken);
                }
            }

            //if (agence.CoordonneesBancaires != null)
            //{
            //    // TODO : firstordefault sinon
            //    List<AgenceCoordonneesBancaires> compteEquivalent = agence.CoordonneesBancaires.Where(e => e.EstActif && e.Type == request.Type).ToList();
            //    foreach (AgenceCoordonneesBancaires compte in compteEquivalent)
            //    {
            //        _ = await _courtiersServices
            //        .DeactivateAgenceCoordonneesBancairesAsync(
            //            compte.Id,
            //            cancellationToken);
            //    }
            //}

            AgenceCoordonneesBancaires dtoCoordonnees = _mapper.Map<AgenceCoordonneesBancaires>(request);

            // TODO : tester l'activation des coordonnées après l'add
            // çàd faire un service à part pour l'activation ? 
            //dtoCoordonnees.EstActif = true;
            //dtoCoordonnees.DebutDate = DateTimeOffset.Now;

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