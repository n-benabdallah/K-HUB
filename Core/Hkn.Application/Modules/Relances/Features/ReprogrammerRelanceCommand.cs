using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Relances.Models;
using MediatR;

namespace Hkn.Application.Modules.Relances.Features;
public class ReprogrammerRelanceCommand : IRequest<Relance>
{
    public required Relance Relance { get; set; }

    private class Handler : IRequestHandler<ReprogrammerRelanceCommand, Relance>
    {
        private readonly IMapper _mapper;
        private readonly IHokenDbContext _context;
        private readonly IMediator _mediator;

        public Handler(IMapper mapper, IHokenDbContext context, IMediator mediator)
        {
            _mapper = mapper;
            _context = context;
            _mediator = mediator;
        }

        public async Task<Relance> Handle(ReprogrammerRelanceCommand request, CancellationToken cancellationToken)
        {
            await using var transaction = await _context.DatabaseFacade.BeginTransactionAsync(cancellationToken);

            try
            {
                // TODO TASK : faire en sorte que toutes les commandes passent ou aucune (pas de suppression si la création n'a pas fonctionné et inversement)
                RecupererRelanceIdQuery recupererLiaisonCommand = new RecupererRelanceIdQuery() { Id = request.Relance.Id };
                LiaisonRelance liaison = await _mediator.Send(recupererLiaisonCommand, cancellationToken);
                liaison.Relance = _mapper.Map<Relance>(request.Relance);

                SupprimerRelanceCommand supprimerComande = new SupprimerRelanceCommand() { Id = request.Relance.Id };
                _ = await _mediator.Send(supprimerComande, cancellationToken);

                CreerRelanceCommand creerCommande = _mapper.Map<CreerRelanceCommand>(liaison);
                Relance relance = await _mediator.Send(creerCommande, cancellationToken);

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
