using Hkn.Application.CoucheCompta.Interfaces;
using Hkn.Application.CoucheCompta.Models;
using MediatR;

namespace Hkn.Application.CoucheCompta.Features;

public class RecupererQuittanceParIdQuery : IRequest<Quittance>
{
    public required Guid Id { get; set; }

    private class Handler : IRequestHandler<RecupererQuittanceParIdQuery, Quittance>
    {
        private readonly IComptaService _comptaServices;

        public Handler(IComptaService comptaService)
        {
            _comptaServices = comptaService;
        }

        public async Task<Quittance> Handle(RecupererQuittanceParIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                Quittance quittance = await _comptaServices.GetQuittanceByIdAsync(request.Id, cancellationToken);

                return quittance;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}