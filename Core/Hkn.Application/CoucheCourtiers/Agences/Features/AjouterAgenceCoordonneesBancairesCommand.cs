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
                .GetAgenceIdAsync(
                    request.AgenceId,
                    cancellationToken
                );

            bool estSupprimee = await _courtiersServices
                .IsAgenceDeletedAsync(
                    agence.Id,
                    cancellationToken
                );

            if (estSupprimee)
            {
                throw new Exception("L'agence a été supprimée");
            }

            if (agence.CoordonneesBancaires != null)
            {
                List<AgenceCoordonneesBancaires> compteEquivalent = agence.CoordonneesBancaires.Where(e => e.EstActif && e.Type == request.Type).ToList();
                if (compteEquivalent.Count != 0)
                {
                    _ = await _courtiersServices
                    .DeactivateCoordonneesBancairesAsync(
                        compteEquivalent[0].Id,
                        cancellationToken);
                }
            }

            AgenceCoordonneesBancaires dtoCoordonnees = _mapper.Map<AgenceCoordonneesBancaires>(request);

            dtoCoordonnees.EstActif = true;
            dtoCoordonnees.DebutDate = DateTimeOffset.Now;

            AgenceCoordonneesBancaires coordonnees = await _courtiersServices
                .AddAgenceCoordonneesBancairesAsync(
                    dtoCoordonnees,
                    request.AgenceId,
                    cancellationToken
                );
            _ = await _context.SaveChangesAsync(cancellationToken);

            return coordonnees;
        }
    }
}