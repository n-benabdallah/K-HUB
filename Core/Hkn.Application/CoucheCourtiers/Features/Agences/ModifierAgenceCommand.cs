using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Agences;
public class ModifierAgenceCommand : IRequest<Agence>
{
    public required Agence Agence { get; set; }

    private class Handler : IRequestHandler<ModifierAgenceCommand, Agence>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<Agence> Handle(ModifierAgenceCommand request, CancellationToken cancellationToken)
        {
            Agence agenceDto = request.Agence;

            if (agenceDto.NomCommercial == null || agenceDto.NomCommercial.Replace(" ", "") == string.Empty)
                agenceDto.NomCommercial = agenceDto.RaisonSociale;

            Agence agence = await _courtiersServices
                 .GetAgenceByIdAsync(
                     request.Agence.Id,
                     cancellationToken
                 );

            if (agence.Statut != request.Agence.Statut)
                throw new ArgumentException("On ne peut pas changer le statut d'une agence");

            //if (agence.Type != request.Agence.Type)
            //{
            //    throw new ArgumentException("On ne peut pas changer le type d'une agence");
            //}

            //// TODO : trouver une solution pour ne pas avoir la suppression
            //agenceDto.CoordonneesBancaires = agence.CoordonneesBancaires;
            //agenceDto.CoordonneesPostales = agence.CoordonneesPostales;
            //agenceDto.Emails = agence.Emails;
            //agenceDto.Telephones = agence.Telephones;
            //agenceDto.MomentsCles = agence.MomentsCles;

            Agence agenceRes = await _courtiersServices
                .UpdateAgenceAsync(
                    agenceDto,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return agenceRes;
        }
    }
}