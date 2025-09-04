using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCompta.Interfaces;
using Hkn.Application.CoucheCompta.Models;
using MediatR;

namespace Hkn.Application.CoucheCompta.Features;

public class ModifierQuittance_TransactionCommand : IRequest<Quittance_Transaction>
{
    public required Quittance_Transaction Quittance_Transaction { get; set; }

    public class Handler : IRequestHandler<ModifierQuittance_TransactionCommand, Quittance_Transaction>
    {
        private readonly IComptaService _comptaServices;
        private readonly IHokenDbContext _context;

        public Handler(IComptaService comptaService, IHokenDbContext context)
        {
            _comptaServices = comptaService;
            _context = context;
        }

        public async Task<Quittance_Transaction> Handle(ModifierQuittance_TransactionCommand request, CancellationToken cancellationToken)
        {
            try
            {
                Quittance_Transaction quittance_transaction = await _comptaServices
                    .UpdateQuittance_TransactionAsync(
                        request.Quittance_Transaction,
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