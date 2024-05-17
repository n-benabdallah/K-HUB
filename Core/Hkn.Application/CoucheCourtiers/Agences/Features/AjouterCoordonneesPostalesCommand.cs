using AutoMapper;
using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class AjouterCoordonneesPostalesCommand : IRequest<AgenceCoordonneesPostales>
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

    private class Handler : IRequestHandler<AjouterCoordonneesPostalesCommand, AgenceCoordonneesPostales>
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

        public async Task<AgenceCoordonneesPostales> Handle(AjouterCoordonneesPostalesCommand request, CancellationToken cancellationToken)
        {
            Agence agence = await _courtiersServices
                 .GetAgenceIdAsync(
                     request.AgenceId,
                     cancellationToken
                 );

            //List<AgenceCoordonneesPostales> listeCoordonnees = await _courtiersServices
            //     .ListCoordonneesPostalesIdsAsync(
            //         agence.CoordonneesPostalesIds,
            //         cancellationToken
            //     );

            //List<AgenceCoordonneesPostales> compteEquivalent = listeCoordonnees.Where(e => e.AgenceId == request.AgenceId && e.EstActif && e.Type == request.Type).ToList();
            //if (compteEquivalent.Count != 0)
            //{
            //    compteEquivalent[0].EstActif = false;
            //    compteEquivalent[0].FinDate = DateTime.Now;

            //    _ = await _courtiersServices
            //    .UpdateCoordonneesPostalesAsync(
            //        compteEquivalent[0],
            //        cancellationToken);
            //}

            AgenceCoordonneesPostales dtoCoordonnees = _mapper.Map<AgenceCoordonneesPostales>(request);

            dtoCoordonnees.EstActif = true;
            dtoCoordonnees.DebutDate = DateTimeOffset.Now;

            AgenceCoordonneesPostales coordonnees = await _courtiersServices
                 .AddCoordonneesPostalesAsync(
                     dtoCoordonnees,
                     request.AgenceId,
                     cancellationToken
                 );

            //agence.CoordonneesPostalesIds?.Add(coordonnees.Id);

            //_ = await _courtiersServices
            //    .UpdateAgenceAsync(
            //        agence,
            //        cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return coordonnees;
        }
    }
}