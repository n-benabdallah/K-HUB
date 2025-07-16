using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class CreerAbonnementPaiementRecurrentCommand : IRequest<Abonnement>
{
    public Guid TransactionId { get; set; }

    private class Handler : IRequestHandler<CreerAbonnementPaiementRecurrentCommand, Abonnement>
    {
        private readonly IHokenDbContext _context;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;

        public Handler( IHokenDbContext context, IMapper mapper, IMediator mediator)
        {
            _context = context;
            _mapper = mapper;
            _mediator = mediator;
        }

        public async Task<Abonnement> Handle(CreerAbonnementPaiementRecurrentCommand request, CancellationToken cancellationToken)
        {
            await using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction =
                await _context.DatabaseFacade.BeginTransactionAsync(cancellationToken);

            try
            {
                RenseignerAbonnementCBInfosCommand majCommand = _mapper.Map<RenseignerAbonnementCBInfosCommand>(request);
                Abonnement abonnement = await _mediator.Send(majCommand, cancellationToken);

                DemarrerAbonnementCommand startCommand = _mapper.Map<DemarrerAbonnementCommand>(abonnement);
                Abonnement abonnementLance = await _mediator.Send(startCommand, cancellationToken);

                _ = await _context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return abonnementLance;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);

                throw new Exception(ex.Message);
            }
        }
    }
}