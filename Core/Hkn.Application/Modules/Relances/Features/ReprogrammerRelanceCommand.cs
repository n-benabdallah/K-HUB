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
            await using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction = 
                await _context.DatabaseFacade.BeginTransactionAsync(cancellationToken);

            try
            {
                RecupererRelanceParIdQuery recupererLienCommand = new RecupererRelanceParIdQuery() { Id = request.Relance.Id };
                LienRelance lien = await _mediator.Send(recupererLienCommand, cancellationToken);
                lien.Relance = _mapper.Map<Relance>(request.Relance);

                SupprimerRelanceCommand supprimerCommande = new SupprimerRelanceCommand() { Id = request.Relance.Id };
                _ = await _mediator.Send(supprimerCommande, cancellationToken);

                CreerRelanceCommand creerCommande = _mapper.Map<CreerRelanceCommand>(lien);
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
