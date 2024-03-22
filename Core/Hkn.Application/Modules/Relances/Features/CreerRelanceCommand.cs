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
    public DateTimeOffset? DebutDate { get; set; }
    public required DateTimeOffset FinDate { get; set; }

    // Liaison Relance
    public required LiaisonRelanceCoucheMetier CoucheMetier { get; set; } = LiaisonRelanceCoucheMetier.Dossier;
    public required Guid CoucheMetierId { get; set; }
    public required LiaisonRelanceExterneSysteme ExterneSysteme { get; set; } = LiaisonRelanceExterneSysteme.ModuleRelances;

    private class Handler : IRequestHandler<CreerRelanceCommand, Relance>
    {
        private readonly IRelancesService _relancesServices;
        private readonly ILiaisonsRelancesService _liaisonsRelancesServices;
        private readonly IHokenDbContext _context;
        private readonly IMapper _mapper;

        public Handler(IRelancesService relancesService, IHokenDbContext context, IMapper mapper, ILiaisonsRelancesService liaisonRelancesService)
        {
            _relancesServices = relancesService;
            _context = context;
            _mapper = mapper;
            _liaisonsRelancesServices = liaisonRelancesService;
        }

        public async Task<Relance> Handle(CreerRelanceCommand request, CancellationToken cancellationToken)
        {
            await using var transaction = await _context.DatabaseFacade.BeginTransactionAsync(cancellationToken);

            try
            {
                LiaisonRelance dtoLiaison = _mapper.Map<LiaisonRelance>(request);

                LiaisonRelance liaison = await _liaisonsRelancesServices
                     .CreateLiaisonRelanceAsync(
                         dtoLiaison,
                         cancellationToken
                     );

                Relance dtoRelance = _mapper.Map<Relance>(request);
                dtoRelance.Id = liaison.Id;

                Relance relance = await _relancesServices
                    .CreateRelanceAsync(
                        dtoRelance,
                        cancellationToken);

                liaison.ExterneSystemeId = relance.ExterneId;

                _ = await _liaisonsRelancesServices
                     .UpdateLiaisonRelanceAsync(
                         liaison,
                         cancellationToken
                     );

                _ = await _context.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);

                return relance;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);

                throw new Exception(ex.Message);
            }
        }
    }
}