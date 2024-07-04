using AutoMapper;
using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using Hkn.Application.Modules.Siren.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Agences;
public class AjouterAgenceCoordonneesPostalesCommand : IRequest<AgenceCoordonneesPostales>
{
    public required Guid AgenceId { get; set; }
    public required int NumeroVoie { get; set; }
    public required CoordonneesPostalesType Type { get; set; }
    public string? Bis { get; set; }
    public required string TypeVoie { get; set; }
    public required string LibelleVoie { get; set; }
    public string? ComplementAdresse { get; set; }
    public string? CodeCommune { get; set; }
    public required string CodePostal { get; set; }
    public string? LibelleCommune { get; set; }
    public string? Cedex { get; set; }
    public string? CodePaysEtranger { get; set; }
    public string? Adresse { get; set; }
    public string? Latitude { get; set; }
    public string? Longitude { get; set; }

    private class Handler : IRequestHandler<AjouterAgenceCoordonneesPostalesCommand, AgenceCoordonneesPostales>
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

        public async Task<AgenceCoordonneesPostales> Handle(AjouterAgenceCoordonneesPostalesCommand request, CancellationToken cancellationToken)
        {
            Agence agence = await _courtiersServices
                 .GetAgenceByIdAsync(
                     request.AgenceId,
                     cancellationToken
                 );

            if (agence.EstSupprime)
                throw new Exception("L'agence a été supprimée");

            AgenceCoordonneesPostalesFiltre filtreCompteEquivalent = new AgenceCoordonneesPostalesFiltre()
            {
                AgenceId = request.AgenceId,
                InclureNonActif = false,
                Type = request.Type,
                InclureSupprime = false
            };

            List<AgenceCoordonneesPostales>? comptesEquivalents = await _courtiersServices
                .FilterAgenceCoordonneesPostalesAsync(
                    filtreCompteEquivalent,
                    cancellationToken
                );

            if (comptesEquivalents.Any())
            {
                foreach (AgenceCoordonneesPostales compte in comptesEquivalents)
                {
                    _ = await _courtiersServices
                    .DeactivateAgenceCoordonneesPostalesAsync(
                        compte.Id,
                        cancellationToken);
                }
            }

            AgenceCoordonneesPostales dtoCoordonnees = _mapper.Map<AgenceCoordonneesPostales>(request);

            AgenceCoordonneesPostales coordonnees = await _courtiersServices
                 .AddAgenceCoordonneesPostalesAsync(
                     dtoCoordonnees,
                     cancellationToken
                 );

            _ = await _courtiersServices
                    .ReactivateAgenceCoordonneesPostalesAsync(
                        coordonnees.Id,
                        cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return coordonnees;
        }
    }
}