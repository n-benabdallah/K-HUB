using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCompta.Models;
using MediatR;

namespace Hkn.Application.CoucheCompta.Features;

public class LierTransactionQuittancesCommand : IRequest<List<Quittance_Transaction>>
{
    public required Guid DossierId { get; set; }
    public required Guid TransactionId { get; set; }
    public List<Guid> QuittancesId { get; set; } = [];

    private class Handler : IRequestHandler<LierTransactionQuittancesCommand, List<Quittance_Transaction>>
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

        public async Task<List<Quittance_Transaction>> Handle(LierTransactionQuittancesCommand request, CancellationToken cancellationToken)
        {
            try
            {
                List<Quittance_Transaction> result = [];

                foreach(Guid quittanceId in request.QuittancesId)
                {
                    LierTransactionQuittanceCommand command = new() { DossierId = request.DossierId, TransactionId = request.TransactionId, QuittanceId = quittanceId };
                    Quittance_Transaction? qt = await _mediator.Send(command, cancellationToken);

                    if (qt != null)
                    {
                        result.Add(qt);
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
