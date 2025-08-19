using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCompta.Interfaces;
using Hkn.Application.CoucheCompta.Models;
using MediatR;

namespace Hkn.Application.CoucheCompta.Features;

public class RecupererQuittance_TransactionParIdQuery : IRequest<Quittance_Transaction>
{
    public required Guid QuittanceId { get; set; }
    public required Guid TransactionId { get; set; }

    private class Handler : IRequestHandler<RecupererQuittance_TransactionParIdQuery, Quittance_Transaction>
    {
        private readonly IComptaService _comptaServices;
        private readonly IHokenDbContext _context;
        private readonly IMapper _mapper;

        public Handler(IComptaService comptaService, IHokenDbContext context, IMapper mapper)
        {
            _comptaServices = comptaService;
            _context = context;
            _mapper = mapper;
        }

        public async Task<Quittance_Transaction> Handle(RecupererQuittance_TransactionParIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                Quittance_Transaction quittance_transaction = await _comptaServices
                    .GetQuittance_TransactionByIdAsync(
                        request.QuittanceId,
                        request.TransactionId,
                        cancellationToken);

                _ = await _context.SaveChangesAsync(cancellationToken);

                return quittance_transaction;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}