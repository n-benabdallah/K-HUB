using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCompta.Interfaces;
using Hkn.Application.CoucheCompta.Models;
using MediatR;

namespace Hkn.Application.CoucheCompta.Features;

public class SupprimerQuittance_TransactionCommand : IRequest<Quittance_Transaction>
{
    public required Guid QuittanceId { get; set; }
    public required Guid TransactionId { get; set; }

    private class Handler : IRequestHandler<SupprimerQuittance_TransactionCommand, Quittance_Transaction>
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

        public async Task<Quittance_Transaction> Handle(SupprimerQuittance_TransactionCommand request, CancellationToken cancellationToken)
        {
            try
            {
                Quittance_Transaction quittance_transaction = await _comptaServices
                    .DeleteQuittance_TransactionAsync(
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