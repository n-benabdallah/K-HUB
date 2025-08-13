using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCompta.Models;
using MediatR;

namespace Hkn.Application.CoucheCompta.Features;

public class ValiderQuittanceDansEcheanceCommand : IRequest<Echeance>
{
    public required Guid QuittanceId { get; set; }

    private class Handler : IRequestHandler<ValiderQuittanceDansEcheanceCommand, Echeance>
    {
        private readonly IHokenDbContext _context;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;

        public Handler(IHokenDbContext context, IMapper mapper, IMediator mediator)
        {
            _context = context;
            _mapper = mapper;
            _mediator = mediator;
        }

        public async Task<Echeance> Handle(ValiderQuittanceDansEcheanceCommand request, CancellationToken cancellationToken)
        {
            await using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction =
                await _context.DatabaseFacade.BeginTransactionAsync(cancellationToken);
            try
            {
                ValiderQuittanceCommand validerQuittanceCommand = _mapper.Map<ValiderQuittanceCommand>(request);
                Quittance quittanceValidee = await _mediator.Send(validerQuittanceCommand, cancellationToken);

                PayerPartiellementEcheanceCommand payerEcheanceCommand = new()
                {
                    EcheanceId = quittanceValidee.EcheanceId,
                    Montant = quittanceValidee.ClientSommeTTC
                };
                Echeance echeance = await _mediator.Send(payerEcheanceCommand, cancellationToken);
                
                _ = await _context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return echeance;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);
                throw new Exception(ex.Message);
            }
        }
    }
}