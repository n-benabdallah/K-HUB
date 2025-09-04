using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCompta.Models;
using MediatR;

namespace Hkn.Application.CoucheCompta.Features;

public class PasserQuittanceImpayeCascadeCommand : IRequest<Quittance>
{
    public required Guid QuittanceId { get; set; }

    private class Handler : IRequestHandler<PasserQuittanceImpayeCascadeCommand, Quittance>
    {
        private readonly IHokenDbContext _context;
        private readonly IMediator _mediator;

        public Handler(IHokenDbContext context, IMediator mediator)
        {
            _context = context;
            _mediator = mediator;
        }

        public async Task<Quittance> Handle(PasserQuittanceImpayeCascadeCommand request, CancellationToken cancellationToken)
        {
            await using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction =
                await _context.DatabaseFacade.BeginTransactionAsync(cancellationToken);

            try
            {
                PasserQuittanceImpayeCommand quittanceCommand = new() { QuittanceId = request.QuittanceId };
                Quittance quittance = await _mediator.Send(quittanceCommand, cancellationToken);

                PasserEcheanceImpayeCommand echeanceCommand = new() { EcheanceId = quittance.EcheanceId };
                Echeance echeance = await _mediator.Send(echeanceCommand, cancellationToken);

                _ = await _context.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);

                return quittance;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);

                throw new Exception(ex.Message);
            }
        }
    }
}