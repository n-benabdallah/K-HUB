using AutoMapper;
using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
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
            {
                throw new Exception("L'agence a été supprimée");
            }

            if (agence.CoordonneesPostales != null)
            {
                AgenceCoordonneesPostales? compteEquivalent = agence.CoordonneesPostales.FirstOrDefault(e => e.EstActif && e.Type == request.Type && e.EstSupprime == false);
                if (compteEquivalent != null)
                {
                    _ = await _courtiersServices
                    .DeactivateAgenceCoordonneesPostalesAsync(
                        compteEquivalent.Id,
                        cancellationToken);
                }
                //List<AgenceCoordonneesPostales> compteEquivalent = agence.CoordonneesPostales.Where(e => e.EstActif && e.Type == request.Type).ToList();
                //if (compteEquivalent.Count != 0)
                //{
                //    _ = await _courtiersServices
                //    .DeactivateCoordonneesPostalesAsync(
                //        compteEquivalent[0].Id,
                //        cancellationToken);
                //}
            }

            AgenceCoordonneesPostales dtoCoordonnees = _mapper.Map<AgenceCoordonneesPostales>(request);

            // dtoCoordonnees.EstActif = true;
            //dtoCoordonnees.DebutDate = DateTimeOffset.Now;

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