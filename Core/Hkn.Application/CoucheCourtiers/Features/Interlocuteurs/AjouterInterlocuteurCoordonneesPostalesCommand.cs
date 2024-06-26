using AutoMapper;
using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
public class AjouterInterlocuteurCoordonneesPostalesCommand : IRequest<InterlocuteurCoordonneesPostales>
{
    public required Guid InterlocuteurId { get; set; }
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

    private class Handler : IRequestHandler<AjouterInterlocuteurCoordonneesPostalesCommand, InterlocuteurCoordonneesPostales>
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

        public async Task<InterlocuteurCoordonneesPostales> Handle(AjouterInterlocuteurCoordonneesPostalesCommand request, CancellationToken cancellationToken)
        {
            Interlocuteur interlocuteur = await _courtiersServices
                 .GetInterlocuteurByIdAsync(
                     request.InterlocuteurId,
                     cancellationToken
                 );

            if (interlocuteur.EstSupprime)
            {
                throw new Exception("L'interlocuteur a été supprimée");
            }

            if (interlocuteur.CoordonneesPostales != null)
            {
                InterlocuteurCoordonneesPostales? compteEquivalent = interlocuteur.CoordonneesPostales.FirstOrDefault(e => e.EstActif && e.Type == request.Type && e.EstSupprime == false);
                if (compteEquivalent != null)
                {
                    _ = await _courtiersServices
                    .DeactivateInterlocuteurCoordonneesPostalesAsync(
                        compteEquivalent.Id,
                        cancellationToken);
                }
            }

            InterlocuteurCoordonneesPostales dtoCoordonnees = _mapper.Map<InterlocuteurCoordonneesPostales>(request);

            InterlocuteurCoordonneesPostales coordonnees = await _courtiersServices
                 .AddInterlocuteurCoordonneesPostalesAsync(
                     dtoCoordonnees,
                     cancellationToken
                 );

            _ = await _courtiersServices
                    .ReactivateInterlocuteurCoordonneesPostalesAsync(
                        coordonnees.Id,
                        cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return coordonnees;
        }
    }
}