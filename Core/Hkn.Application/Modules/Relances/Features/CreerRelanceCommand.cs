using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Relances.Enums;
using Hkn.Application.Modules.Relances.Interfaces;
using Hkn.Application.Modules.Relances.Models;
using MediatR;

namespace Hkn.Application.Modules.Relances.Features;
public class CreerRelanceCommand : IRequest<Relance>
{
    public required RelanceStatut Statut { get; set; } = RelanceStatut.Cree;
    public required RelanceType Type { get; set; }
    public required RelanceFrequence Frequence { get; set; }
    public required RelanceMethode Methode { get; set; }
    public required string? Message { get; set; }
    public required Guid EmetteurId { get; set; } = new Guid();
    public required Guid DestinataireId { get; set; }
    public required bool EstAutomatique { get; set; } = false;
    public required DateTimeOffset DebutDate { get; set; }
    public required DateTimeOffset FinDate { get; set; }

    // Lien Relance
    public required LienRelanceCoucheMetier CoucheMetier { get; set; } = LienRelanceCoucheMetier.Dossier;
    public required Guid CoucheMetierId { get; set; }
    public required LienRelanceModule Module { get; set; } = LienRelanceModule.ModuleRelances;

    private class Handler : IRequestHandler<CreerRelanceCommand, Relance>
    {
        private readonly IRelancesService _relancesServices;
        private readonly ILiensRelancesService _liensRelancesServices;
        private readonly IHokenDbContext _context;
        private readonly IMapper _mapper;

        public Handler(IRelancesService relancesService, IHokenDbContext context, IMapper mapper, ILiensRelancesService lienRelancesService)
        {
            _relancesServices = relancesService;
            _context = context;
            _mapper = mapper;
            _liensRelancesServices = lienRelancesService;
        }

        public async Task<Relance> Handle(CreerRelanceCommand request, CancellationToken cancellationToken)
        {
            try
            {
                LienRelance dtoLien = _mapper.Map<LienRelance>(request);

                LienRelance lien = await _liensRelancesServices
                     .CreateLienRelanceAsync(
                         dtoLien,
                         cancellationToken
                     );

                Relance dtoRelance = _mapper.Map<Relance>(request);
                dtoRelance.Id = lien.Id;

                Relance relance = await _relancesServices
                    .CreateRelanceAsync(
                        dtoRelance,
                        cancellationToken);

                lien.ModuleId = relance.ModuleId;

                _ = await _liensRelancesServices
                     .UpdateLienRelanceAsync(
                         lien,
                         cancellationToken
                     );

                _ = await _context.SaveChangesAsync(cancellationToken);

                return relance;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}