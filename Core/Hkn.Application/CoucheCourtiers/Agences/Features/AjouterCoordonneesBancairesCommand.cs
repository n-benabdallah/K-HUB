using AutoMapper;
using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Enums;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using Hkn.Domain.Modules.Notes.Enums;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class AjouterCoordonneesBancairesCommand : IRequest<AgenceCoordonneesBancaires>
{
    public required Guid AgenceId { get; set; }
    public required CoordonneesBancairesType Type { get; set; }
    public required string Titulaire { get; set; }
    public required string Domiciliation { get; set; }
    public required string Iban { get; set; }
    public required string Bic { get; set; }

    private class Handler : IRequestHandler<AjouterCoordonneesBancairesCommand, AgenceCoordonneesBancaires>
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

        public async Task<AgenceCoordonneesBancaires> Handle(AjouterCoordonneesBancairesCommand request, CancellationToken cancellationToken)
        {
                Agence agence = await _courtiersServices
                     .GetAgenceIdAsync(
                         request.AgenceId,
                         cancellationToken
                     );

                List<AgenceCoordonneesBancaires> listeCoordonnees = await _courtiersServices
                     .ListCoordonneesBancairesIdsAsync(
                         agence.CoordonneesBancairesIds,
                         cancellationToken
                     );

                List<AgenceCoordonneesBancaires>  compteEquivalent = listeCoordonnees.Where(e => e.AgenceId == request.AgenceId && e.EstActif && e.Type == request.Type).ToList();
                if (compteEquivalent.Count != 0)
                {
                    compteEquivalent[0].EstActif = false;
                    compteEquivalent[0].FinDate = DateTime.Now;

                    _ = await _courtiersServices
                    .UpdateCoordonneesBancairesAsync(
                        compteEquivalent[0],
                        cancellationToken);
                }

                AgenceCoordonneesBancaires dtoCoordonnees = _mapper.Map<AgenceCoordonneesBancaires>(request);

                dtoCoordonnees.EstActif = true;
                dtoCoordonnees.DebutDate = DateTimeOffset.Now;

                AgenceCoordonneesBancaires coordonnees = await _courtiersServices
                     .AddCoordonneesBancairesAsync(
                         dtoCoordonnees,
                         request.AgenceId,
                         cancellationToken
                     );

                agence.CoordonneesBancairesIds?.Add(coordonnees.Id);

                _ = await _courtiersServices
                    .UpdateAgenceAsync(
                        agence,
                        cancellationToken);

                _ = await _context.SaveChangesAsync(cancellationToken);

                return coordonnees;
        
        }
    }
}